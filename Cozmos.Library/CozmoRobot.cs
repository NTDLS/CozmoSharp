using Cozmos.Library.Face;
using Cozmos.Library.Messages;
using Cozmos.Library.Protocol;
using Cozmos.Library.Reactions;
using Cozmos.Library.Speech;
using Cozmos.Library.Vision;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Icon = Cozmos.Library.Face.Icon;  // Windows also has something called Icon

namespace Cozmos.Library
{
    /// <summary>
    /// Cozmo himself. This is the class that the apps use.
    /// The PC must already be on his Wi-Fi network. After that, he reconnects by himself if
    /// contact is lost.
    /// </summary>
    public class CozmoRobot : IDisposable
    {
        public const float MinHeadDegrees = -25;
        public const float MaxHeadDegrees = 44.5f;
        public const float MinArmHeightMm = 32;
        public const float MaxArmHeightMm = 92;

        // Gentle speeds, in radians per second and radians per second squared.
        private const float HeadSpeed = 3;
        private const float HeadAcceleration = 8;
        private const float ArmSpeed = 1;
        private const float ArmAcceleration = 5;

        /// <summary>Reactions are livelier. This is for both head and arm.</summary>
        private const float ReactionAcceleration = 20;

        public const int MaxTextLength = 300;

        /// <summary>A bright picture that never moves could leave marks on his screen.</summary>
        public const float MaxShowSeconds = 60;

        private static readonly TimeSpan PhotoTimeout = Camera.StartupTime + TimeSpan.FromSeconds(2);

        /// <summary>From here he sees a cat on the floor, and somebody who sits at the table.</summary>
        private const float VisitorHeadDegrees = 15;

        /// <summary>How often he checks for visitors while he waits. Each check takes a processor about 0.2 seconds.</summary>
        public static readonly TimeSpan VisitorInterval = TimeSpan.FromMilliseconds(500);

        /// <summary>Enough for his head to get from one end to the other.</summary>
        private static readonly TimeSpan HeadTime = TimeSpan.FromSeconds(1);
        private static readonly TimeSpan WatchdogInterval = TimeSpan.FromMilliseconds(50);
        private static readonly IPEndPoint RobotAddress = new IPEndPoint(IPAddress.Parse("172.31.1.1"), 5551);
        private static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan ContactTimeout = TimeSpan.FromSeconds(1);
        private static readonly TimeSpan ReconnectInterval = TimeSpan.FromSeconds(2);

        private readonly ManualResetEventSlim _firstSensorsReceived = new ManualResetEventSlim();
        private readonly Voice _voice = new Voice();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly BatteryMonitor _battery;
        private readonly Eyes _eyes = new Eyes(new Random());
        private readonly ReactionPlayer _reactionPlayer;
        private readonly VisitorLog _visitors = new VisitorLog();
        private readonly object _oneActionAtATime = new object();
        private ReactionWheels? _reactionWheels;
        private Reconnector? _reconnector;
        private CozmoWifi? _wifi;
        private Connection? _connection;
        private Reflexes? _reflexes;
        private Mover? _mover;
        private Scanner? _scanner;
        private CubeLifter? _lifter;
        private FramePlayer? _framePlayer;
        private Camera? _camera;
        private Timer? _watchdog;
        private volatile SensorState? _sensors;

        /// <summary>Where his head was last told to go, or null if it has not moved yet.</summary>
        private float? _headTarget;
        private volatile int _volumePercent = 5;
        private volatile int _stopCount;

        public CozmoRobot()
        {
            _battery = new BatteryMonitor(() => _clock.Elapsed);
            _reactionPlayer = new ReactionPlayer(PerformStep, UpdateReaction, () => _clock.Elapsed, Thread.Sleep);
        }

        /// <summary>The latest sensor readings, or null while he is not connected.</summary>
        public SensorState? Sensors
        {
            get { return _sensors; }
        }

        public int FirmwareVersion { get; private set; }

        public uint SerialNumber { get; private set; }

        /// <summary>False if we never connected, or if he has gone quiet.</summary>
        public bool IsConnected
        {
            get
            {
                Connection? connection = _connection;
                return connection != null && _sensors != null && connection.TimeSinceLastContact < ContactTimeout;
            }
        }

        /// <summary>True while contact is lost and we are trying to get him back.</summary>
        public bool IsReconnecting
        {
            get { return _reconnector != null && _reconnector.IsReconnecting; }
        }

        /// <summary>True when he needs to go to his charger soon.</summary>
        public bool IsBatteryLow
        {
            get { return _battery.IsLow; }
        }

        /// <summary>
        /// Connects and waits until sensor readings arrive. This can take a few seconds.
        /// From then on, he reconnects by himself until Disconnect is called.
        /// </summary>
        public void Connect()
        {
            Disconnect();
            OpenConnection();
            _wifi = CozmoWifi.FindCurrent();
            _reconnector = new Reconnector(GetSilence, Reconnect, ReconnectInterval);
            _reconnector.Start();
        }

        public void Disconnect()
        {
            _reconnector?.Stop();
            _reconnector = null;
            CloseConnection();
        }

        /// <summary>Tries once. He measures his position from the start again afterward.</summary>
        private void Reconnect()
        {
            CloseConnection();
            _wifi?.RejoinIfNeeded();
            OpenConnection();
        }

        private TimeSpan GetSilence()
        {
            return _connection?.TimeSinceLastContact ?? TimeSpan.MaxValue;
        }

        private void OpenConnection()
        {
            try
            {
                _connection = new Connection(RobotAddress);
            }
            catch (SocketException)
            {
                throw new CozmoException("This PC is not on any network.");
            }
            _reflexes = new Reflexes(SendWheelSpeeds, () => _clock.Elapsed);
            _mover = new Mover(_reflexes, () => _sensors, Thread.Sleep);
            _camera = new Camera(Send);
            _scanner = new Scanner(_mover, TakeSteadyPhoto, () => _sensors, FindCubes, FindVisitors);
            _lifter = new CubeLifter(
                _scanner, _mover, _reflexes, () => FindCubes(TakePhotoWithDirection()),
                () => CubeFinder.FindHeld(TakePhoto()), SetHeadAngle, SetArmHeight, Thread.Sleep);
            try
            {
                if (!_connection.LocalAddress.ToString().StartsWith(CozmoWifi.AddressStart))
                {
                    throw new CozmoException("This PC is not on Cozmo's Wi-Fi network.");
                }

                _connection.PacketReceived += HandlePacket;
                _connection.Open();

                if (!_firstSensorsReceived.Wait(StartupTimeout))
                {
                    throw new CozmoException("Cozmo answered, but he did not send any sensor readings.");
                }

                Send(Commands.EnableAnimationState());
                _framePlayer = new FramePlayer(Send, _eyes);
                _framePlayer.Start();
                SendVolume();
                _camera.Start();
                if (_battery.IsLow)
                {
                    ShowBatteryWarning();
                }

                _watchdog = new Timer(state => _reflexes?.CheckTimeouts(), null, WatchdogInterval, WatchdogInterval);
            }
            catch
            {
                CloseConnection();
                throw;
            }
        }

        private void CloseConnection()
        {
            _watchdog?.Dispose();
            _watchdog = null;
            _framePlayer?.Stop();
            _framePlayer = null;
            _camera?.Stop();
            Stop();
            _connection?.Close();  // waits until he has received the stop
            _connection = null;
            _reflexes = null;
            _mover = null;
            _scanner = null;
            _lifter = null;
            _camera = null;
            _sensors = null;
            _headTarget = null;
            _firstSensorsReceived.Reset();
        }

        public void Dispose()
        {
            Disconnect();
            _voice.Dispose();
            GC.SuppressFinalize(this);
        }

        /// <summary>The dangers that are keeping him from driving, if any.</summary>
        public List<Hazard> GetHazards()
        {
            List<Hazard> hazards = _reflexes?.GetHazards() ?? new List<Hazard>();
            if (IsReconnecting && !hazards.Contains(Hazard.ContactLost))
            {
                hazards.Add(Hazard.ContactLost);
            }
            return hazards;
        }

        /// <summary>
        /// Sets the wheel speeds in millimeters per second. Negative is backward.
        /// Call it at least every 0.4 seconds to keep driving, and call Stop when done.
        /// Returns false if it is not safe to drive. See Reflexes for the rules.
        /// </summary>
        public bool Drive(float left, float right)
        {
            return !IsReconnecting && _reflexes != null && _reflexes.Drive(left, right);
        }

        /// <summary>
        /// Drives straight for a distance, and returns when done. Negative is backward, where
        /// he cannot sense edges.
        /// </summary>
        public MoveResult DriveDistance(float millimeters, Speed speed = Speed.Normal)
        {
            return RunAlone(() => GetMover().DriveDistance(millimeters, speed));
        }

        /// <param name="millimeters">Negative is backward.</param>
        /// <param name="wheelSpeed">Millimeters per second.</param>
        public MoveResult DriveDistance(float millimeters, float wheelSpeed)
        {
            return RunAlone(() => GetMover().DriveDistance(millimeters, wheelSpeed));
        }

        /// <summary>Turns on the spot, and returns when done. Positive is left.</summary>
        public MoveResult Turn(float degrees, Speed speed = Speed.Normal)
        {
            return RunAlone(() => GetMover().Turn(degrees, speed));
        }

        /// <param name="degrees">Positive is left.</param>
        /// <param name="wheelSpeed">Millimeters per second. One track goes forward this fast, and the other one backward.</param>
        public MoveResult Turn(float degrees, float wheelSpeed)
        {
            return RunAlone(() => GetMover().Turn(degrees, wheelSpeed));
        }

        /// <summary>Stops the wheels, head and arm, and ends any move or reaction.</summary>
        public void Stop()
        {
            Interlocked.Increment(ref _stopCount);
            _reactionPlayer.Cancel();
            _lifter?.Cancel();
            _scanner?.Cancel();
            _mover?.Cancel();
            _reflexes?.Stop();
            Send(Commands.StopAllMotors());
        }

        /// <summary>0 is level, and positive is up.</summary>
        public void SetHeadAngle(float degrees)
        {
            MoveHead(degrees, HeadSpeed, HeadAcceleration);
        }

        private void MoveHead(float degrees, float speed, float acceleration)
        {
            degrees = Math.Clamp(degrees, MinHeadDegrees, MaxHeadDegrees);
            _headTarget = degrees;
            Send(Commands.SetHeadAngle(float.DegreesToRadians(degrees), speed, acceleration));
        }

        public void SetArmHeight(float heightMm)
        {
            MoveArm(heightMm, ArmSpeed, ArmAcceleration);
        }

        private void MoveArm(float heightMm, float speed, float acceleration)
        {
            heightMm = Math.Clamp(heightMm, MinArmHeightMm, MaxArmHeightMm);
            Send(Commands.SetArmHeight(heightMm, speed, acceleration));
        }

        /// <summary>
        /// Performs a reaction, and returns when he is done. Any danger ends it early. On his
        /// charger he leaves out the wheels, so that he does not drive off it.
        /// </summary>
        public ReactionResult React(Reaction reaction)
        {
            return RunAlone(() => PerformReaction(reaction));
        }

        private ReactionResult PerformReaction(Reaction reaction)
        {
            SensorState sensors = _sensors ?? throw new CozmoException("Cozmo is not connected.");
            float headBefore = _headTarget ?? sensors.HeadAngleDegrees;
            float armBefore = sensors.ArmHeightMm;
            Emotion emotionBefore = _eyes.AreClosed ? Emotion.Neutral : _eyes.Emotion;  // closed means asleep
            if (reaction != Reaction.WakeUp)
            {
                _eyes.AreClosed = false;
            }

            bool usesWheels = ReactionScripts.UsesWheels(reaction);
            bool skipsWheels = usesWheels && sensors.IsOnCharger;
            _reactionWheels = usesWheels && !skipsWheels ? new ReactionWheels(GetReflexes(), () => _sensors) : null;
            _reactionWheels?.Start();

            bool isComplete = _reactionPlayer.Play(ReactionScripts.Get(reaction));

            List<Hazard> hazards = GetHazards();
            _reactionWheels?.Stop();
            _eyes.LookAround();
            if (!isComplete)
            {
                Emotion = emotionBefore;
                string reason = hazards.Count == 0
                    ? "he was told to stop"
                    : string.Join(", ", hazards.Select(HazardText.Describe));
                return new ReactionResult(false, $"{reaction} ended early: {reason}");
            }

            if (!ReactionScripts.ChangesHim(reaction))
            {
                Emotion = emotionBefore;
                SetHeadAngle(headBefore);
                SetArmHeight(armBefore);
            }
            return new ReactionResult(true, skipsWheels
                ? $"{reaction} done, without his wheels because he is on his charger"
                : $"{reaction} done");
        }

        /// <summary>Returns false when a reaction has to end.</summary>
        private bool UpdateReaction(ReactionStep step)
        {
            return IsConnected && (_reactionWheels == null || _reactionWheels.Update(step));
        }

        /// <summary>
        /// Two moves or reactions at once would fight over his wheels, so the second one is
        /// refused.
        /// </summary>
        private T RunAlone<T>(Func<T> action)
        {
            if (!Monitor.TryEnter(_oneActionAtATime))
            {
                throw new CozmoException("Cozmo is still busy with another move or reaction.");
            }
            try
            {
                return action();
            }
            finally
            {
                Monitor.Exit(_oneActionAtATime);
            }
        }

        /// <summary>Starts everything in one step of a reaction.</summary>
        private void PerformStep(ReactionStep step)
        {
            if (step.Emotion != null)
            {
                _eyes.Emotion = step.Emotion.Value;
            }
            if (step.CloseEyes != null)
            {
                _eyes.AreClosed = step.CloseEyes.Value;
            }
            if (step.Look != null)
            {
                _eyes.LookAt(step.Look.Value.Right, step.Look.Value.Down);
            }
            else
            {
                _eyes.LookAround();
            }
            if (step.Head != null)
            {
                MoveHead(step.Head.Value, step.HeadSpeed, ReactionAcceleration);
            }
            if (step.Arm != null)
            {
                MoveArm(step.Arm.Value, step.ArmSpeed, ReactionAcceleration);
            }
            if (step.Lights != null)
            {
                SetBackLights(step.Lights.Value, LightEffect.Steady);
            }
            if (step.Chirp != null)
            {
                Task.Run(() => ChirpIfQuiet(step.Chirp.Value));  // in the background, because the next step cannot wait
            }
        }

        /// <summary>The newest camera picture as a JPEG file, or null if there is none yet.</summary>
        public byte[]? LatestJpeg
        {
            get { return _camera?.LatestJpeg; }
        }

        /// <summary>
        /// His infrared light, which people can't see. It switches on by itself when it is too dark for his camera.
        /// </summary>
        public bool IsHeadlightOn
        {
            get { return _camera?.IsHeadlightOn == true; }
        }

        /// <summary>Waits for the next camera picture and returns it as a JPEG file.</summary>
        public byte[] TakePhoto()
        {
            byte[]? jpeg = _camera?.WaitForNewJpeg(PhotoTimeout);
            return jpeg ?? throw new CozmoException("Cozmo's camera did not send a picture.");
        }

        /// <summary>The same, together with where he was looking.</summary>
        public Photo TakePhotoWithDirection()
        {
            byte[] jpeg = TakePhoto();
            SensorState sensors = _sensors ?? throw new CozmoException("Cozmo is not connected.");
            return new Photo(jpeg, sensors.HeadingDegrees, sensors.HeadAngleDegrees + sensors.PitchDegrees);
        }

        /// <summary>
        /// Turns to look ahead, left and right, and then back to where he faced. He takes a photo
        /// each time. His head stays as it is.
        /// </summary>
        public ScanResult ScanSides()
        {
            return RunAlone(() => GetScanner().ScanSides());
        }

        /// <summary>The same, but in a full circle, which takes a lot longer.</summary>
        public ScanResult ScanCircle()
        {
            return RunAlone(() => GetScanner().ScanCircle());
        }

        /// <summary>
        /// Levels his head and turns until he sees a cube, and then faces it. He recognizes it by the
        /// marker printed on it, so it does not need a battery.
        /// </summary>
        /// <param name="cube">Which cube to look for, or null for any.</param>
        public CubeSearchResult FindCube(Cube? cube)
        {
            return RunAlone(() =>
            {
                Scanner scanner = GetScanner();
                SetHeadAngle(0);
                Thread.Sleep(HeadTime);
                return scanner.FindCube(cube);
            });
        }

        /// <summary>
        /// Finds a cube, lines up with it, drives in while steering by his camera, and lifts it. If it is
        /// still standing there, he tries once more.
        /// </summary>
        /// <param name="cube">Which cube to pick up, or null for the first one that he sees.</param>
        public CubeLiftResult PickUpCube(Cube? cube)
        {
            return RunAlone(() =>
            {
                GetScanner();  // refuses on his charger
                return GetLifter().PickUp(cube);
            });
        }

        /// <summary>Lowers the cube that he holds, and backs away 60 mm, where he cannot sense an edge.</summary>
        public CubeLiftResult PutDownCube()
        {
            return RunAlone(() =>
            {
                GetScanner();  // refuses on his charger
                return GetLifter().PutDown();
            });
        }

        /// <summary>
        /// Raises his head a little and turns until he sees a person, cat or dog. Then he faces them, and looks
        /// up at their face.
        /// </summary>
        /// <param name="kind">Who to look for, or null for anybody.</param>
        public VisitorSearchResult FindVisitor(Visitor? kind)
        {
            return RunAlone(() =>
            {
                Scanner scanner = GetScanner();
                SetHeadAngle(VisitorHeadDegrees);
                Thread.Sleep(HeadTime);
                VisitorSearchResult result = scanner.FindVisitor(kind);
                if (result.Visitor != null)
                {
                    _visitors.Remember(new List<SeenVisitor> { result.Visitor }, _clock.Elapsed);
                    LookAtFace(result.Visitor);
                }
                return result;
            });
        }

        /// <summary>
        /// Sits still until a person, cat or dog comes into view, or the time is over. Somebody who was there in
        /// the last minute doesn't count. Aim his head and body before.
        /// </summary>
        /// <param name="time">How long to wait at most.</param>
        /// <param name="greet">Turns to them, looks at their face and does the Greet reaction.</param>
        public VisitorSearchResult WaitForVisitor(TimeSpan time, bool greet)
        {
            return RunAlone(() =>
            {
                int stopCount = _stopCount;
                TimeSpan end = _clock.Elapsed + time;
                while (_clock.Elapsed < end)
                {
                    if (!IsConnected)
                    {
                        throw new CozmoException("Contact with Cozmo was lost.");
                    }
                    SeenVisitor? visitor = LookForNewVisitors().FirstOrDefault();
                    if (_stopCount != stopCount)
                    {
                        return new VisitorSearchResult(null, "Nobody came before he was told to stop");
                    }
                    if (visitor != null)
                    {
                        string greeting = greet ? $". {Greet(visitor)}" : "";
                        return new VisitorSearchResult(visitor, $"Saw {visitor}{greeting}");
                    }
                    Thread.Sleep(VisitorInterval);
                }
                return new VisitorSearchResult(null, $"{time.TotalSeconds:F0} seconds passed, and nobody new came");
            });
        }

        /// <summary>Returns what he did.</summary>
        private string Greet(SeenVisitor visitor)
        {
            bool canTurn = _sensors?.IsOnCharger == false && GetHazards().Count == 0;
            if (canTurn)
            {
                MoveResult turn = GetMover().Turn(visitor.DegreesLeft, Speed.Normal);
                if (!turn.IsComplete)
                {
                    return $"He could not turn to it. {turn.Message}";
                }
            }
            LookAtFace(visitor);
            return PerformReaction(Reaction.Greet).Message;
        }

        private void LookAtFace(SeenVisitor visitor)
        {
            SetHeadAngle(visitor.HeadDegrees - (_sensors?.PitchDegrees ?? 0));
            Thread.Sleep(HeadTime);
        }

        /// <summary>
        /// Checks the newest picture, and returns who came into view since the last checks. Call this about
        /// every VisitorInterval. It never waits for a picture.
        /// </summary>
        public List<SeenVisitor> LookForNewVisitors()
        {
            byte[]? jpeg = LatestJpeg;
            SensorState? sensors = _sensors;
            if (jpeg == null || sensors == null)
            {
                return new List<SeenVisitor>();
            }
            Photo photo = new Photo(jpeg, sensors.HeadingDegrees, sensors.HeadAngleDegrees + sensors.PitchDegrees);
            return _visitors.Add(FindVisitors(photo), _clock.Elapsed);
        }

        /// <summary>The people, cats and dogs in a photo that he just took. They don't count as new anymore.</summary>
        public List<SeenVisitor> GetVisitors(Photo photo)
        {
            List<SeenVisitor> visitors = FindVisitors(photo);
            _visitors.Remember(visitors, _clock.Elapsed);
            return visitors;
        }

        private static List<SeenVisitor> FindVisitors(Photo photo)
        {
            return VisitorFinder.Find(photo.Jpeg, photo.TiltDegrees);
        }

        private CubeLifter GetLifter()
        {
            return _lifter ?? throw new CozmoException("Cozmo is not connected.");
        }

        private static List<SeenCube> FindCubes(Photo photo)
        {
            return CubeFinder.Find(photo.Jpeg, photo.TiltDegrees);
        }

        private Scanner GetScanner()
        {
            if (_sensors != null && _sensors.IsOnCharger)
            {
                throw new CozmoException("Cozmo is on his charger, where he cannot turn. Drive him forward first.");
            }
            return _scanner ?? throw new CozmoException("Cozmo is not connected.");
        }

        /// <summary>The next picture can still be blurred from the turn, so this uses the one after it.</summary>
        private Photo TakeSteadyPhoto()
        {
            TakePhoto();
            return TakePhotoWithDirection();
        }

        /// <summary>
        /// What his eyes show. It stays that way until it is changed, even if he disconnects
        /// and comes back. Changing it also opens his eyes, if he was asleep.
        /// </summary>
        public Emotion Emotion
        {
            get { return _eyes.Emotion; }
            set
            {
                _eyes.Emotion = value;
                _eyes.AreClosed = false;
            }
        }

        /// <summary>How loud his voice and chirps are, from 0 to 100.</summary>
        public int VolumePercent
        {
            get { return _volumePercent; }
            set
            {
                _volumePercent = Math.Clamp(value, 0, 100);
                SendVolume();
            }
        }

        private void SendVolume()
        {
            Send(Commands.SetVolume((ushort)(_volumePercent * ushort.MaxValue / 100)));
        }

        // The Show methods return at once, so he can talk or move at the same time. Each one
        // replaces what the last one showed, and his eyes come back when the time is over.

        /// <summary>
        /// Shows text on his screen. Text that is too long scrolls by, and is always shown to
        /// the end, even if that takes longer.
        /// </summary>
        public void ShowText(string text, float seconds)
        {
            if (text.Length > MaxTextLength)
            {
                throw new CozmoException($"The text for his screen can be up to {MaxTextLength} characters long.");
            }
            GetFramePlayer().Show(TextPainter.Draw(text, GetFrameCount(seconds)));
        }

        public void ShowIcon(Icon icon, float seconds)
        {
            ShowImage(IconPainter.Draw(icon), seconds);
        }

        /// <summary>
        /// Shows any picture, in black and white and made to fit. Simple drawings with light
        /// lines on black work best.
        /// </summary>
        public void ShowImage(Image picture, float seconds)
        {
            ShowImage(PictureConverter.Convert(picture), seconds);
        }

        /// <summary>Shows a picture that you have drawn pixel by pixel.</summary>
        public void ShowImage(ScreenImage image, float seconds)
        {
            if (!ScreenEncoder.Fits(image))
            {
                throw new CozmoException("The picture has too much fine detail for his screen.");
            }
            GetFramePlayer().Show(Enumerable.Repeat(image, GetFrameCount(seconds)).ToList());
        }

        /// <summary>Brings his eyes back right away.</summary>
        public void ShowEyes()
        {
            GetFramePlayer().Show(new List<ScreenImage>());
        }

        private static int GetFrameCount(float seconds)
        {
            return (int)(Math.Clamp(seconds, 0, MaxShowSeconds) * FramePlayer.FramesPerSecond);
        }

        /// <summary>
        /// Says something out loud, and returns when he is done. If he is already talking,
        /// this waits for its turn.
        /// </summary>
        public void Say(string text)
        {
            lock (_voice)
            {
                GetFramePlayer().Play(_voice.Speak(text));
            }
        }

        /// <summary>Makes a sound without words, and returns when it is done.</summary>
        public void PlayChirp(Chirp chirp)
        {
            lock (_voice)
            {
                GetFramePlayer().Play(CozmoSound.ToFrames(ChirpMaker.Make(chirp)));
            }
        }

        /// <summary>Sets all three lights along his back. Use Color.Black for off.</summary>
        public void SetBackLights(Color color, LightEffect effect)
        {
            SetBackLights(color, color, color, effect);
        }

        public void SetBackLights(Color front, Color middle, Color back, LightEffect effect)
        {
            Send(Commands.SetBackLights(front, middle, back, effect));
        }

        /// <summary>Sets the small red lights on his left and right.</summary>
        public void SetSideLights(bool left, bool right, LightEffect effect)
        {
            Send(Commands.SetSideLights(left, right, effect));
        }

        private Mover GetMover()
        {
            return _mover ?? throw new CozmoException("Cozmo is not connected.");
        }

        private Reflexes GetReflexes()
        {
            return _reflexes ?? throw new CozmoException("Cozmo is not connected.");
        }

        private FramePlayer GetFramePlayer()
        {
            return _framePlayer ?? throw new CozmoException("Cozmo is not connected.");
        }

        private void HandlePacket(Packet packet)
        {
            if (!packet.HasId)
            {
                return;
            }

            // Starting up is a short conversation: he sends his firmware version, we wake up his
            // body, he describes his body, and then we ask for sensor readings.
            switch (packet.Id)
            {
                case MessageId.FirmwareSignature:
                    ReadFirmwareSignature(packet.Data);
                    Send(Commands.Enable());
                    Send(Commands.Enable());  // he only describes his body after the second one
                    break;

                case MessageId.BodyInfo:
                    SerialNumber = BitConverter.ToUInt32(packet.Data, 0);
                    Send(Commands.SetOrigin());
                    Send(Commands.SyncTime());
                    Send(Commands.EnableStopOnCliff(true));
                    break;

                case MessageId.RobotState:
                    SensorState sensors = SensorState.FromBytes(packet.Data);
                    _sensors = sensors;
                    _reflexes?.HandleSensors(sensors);
                    CheckBattery(sensors);
                    _firstSensorsReceived.Set();
                    break;

                case MessageId.AnimationState:
                    // The first 4 bytes are the time.
                    int bytesPlayed = BitConverter.ToInt32(packet.Data, 4);
                    int framesPlayed = BitConverter.ToInt32(packet.Data, 8);
                    _framePlayer?.HandleProgress(framesPlayed, bytesPlayed);
                    break;

                case MessageId.ImageChunk:
                    _camera?.HandleChunk(packet.Data);
                    break;
            }
        }

        private void CheckBattery(SensorState sensors)
        {
            bool wasLow = _battery.IsLow;
            _battery.HandleReading(sensors.BatteryVolts, sensors.IsCharging);

            if (_battery.IsLow && !wasLow)
            {
                ShowBatteryWarning();
                Task.Run(() => ChirpIfQuiet(Chirp.Sleepy));  // in the background, because this must be quick
            }
            else if (wasLow && !_battery.IsLow)
            {
                SetSideLights(false, false, LightEffect.Steady);
            }
        }

        /// <summary>His side lights glow red, for anyone who is near him.</summary>
        private void ShowBatteryWarning()
        {
            SetSideLights(true, true, LightEffect.Pulse);
        }

        /// <summary>Chirps, unless he is already talking or chirping.</summary>
        private void ChirpIfQuiet(Chirp chirp)
        {
            if (!Monitor.TryEnter(_voice))
            {
                return;
            }
            try
            {
                PlayChirp(chirp);
            }
            catch (CozmoException)
            {
                // He has just disconnected, so nobody would hear it.
            }
            finally
            {
                Monitor.Exit(_voice);
            }
        }

        /// <summary>The message is a 2-byte unknown value, a 2-byte length, and then JSON text.</summary>
        private void ReadFirmwareSignature(byte[] data)
        {
            string json = Encoding.UTF8.GetString(data, 4, data.Length - 4);
            using JsonDocument document = JsonDocument.Parse(json);
            FirmwareVersion = document.RootElement.GetProperty("version").GetInt32();
        }

        private void SendWheelSpeeds(float left, float right)
        {
            Send(Commands.DriveWheels(left, right));
        }

        private void Send(Packet packet)
        {
            _connection?.Send(packet);
        }
    }
}
