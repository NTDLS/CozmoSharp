# Cozmos.Library

The library is the part that knows how to talk to Cozmo. Cozmos.Chat and Cozmos.Cockpit
both use it, so his safety rules are the same everywhere.

- **Runs on:** Windows, .NET 10
- **Needs:** the PC joined to Cozmo's own Wi-Fi network (`Cozmo_...`)
- **Does not need:** Anki's app, a phone or the internet

## Quick start

Add a reference to `Cozmos.Library`, and then:

```csharp
using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Reactions;

using CozmoRobot robot = new CozmoRobot();
robot.Connect();

robot.Emotion = Emotion.Happy;
robot.Say("Hello");
robot.React(Reaction.Nod);

MoveResult result = robot.DriveDistance(100);
Console.WriteLine(result.Message);  // "Moved 100 mm", or why he stopped early

File.WriteAllBytes("photo.jpg", robot.TakePhoto());
```

Disposing the robot stops him and disconnects.

## Good to know

- **Units:** millimeters, degrees and seconds. Forward, left and up are positive.
- **One program at a time:** only one program can control him. Close the others first.
- **Waiting:** `Say`, `PlayChirp`, `DriveDistance`, `Turn` and `React` return when he is done. In a
  window, call them with `Task.Run`. Everything else returns right away.
- **Errors:** a `CozmoException` has a message that is fit to show to a person.
- **Doing two things:** he can talk while he moves. A second move or reaction is refused while one is running.

## CozmoRobot

This is the class that you use. The others work behind it.

### Connecting

| Member | What it does |
|---|---|
| `Connect()` | Connects and waits for his first sensor readings. After that he reconnects by himself. |
| `Disconnect()` | Stops him and lets go of him. |
| `IsConnected` | False if he has been silent for a second. |
| `IsReconnecting` | True while contact is lost and the library is trying to get him back. |
| `FirmwareVersion`, `SerialNumber` | About this Cozmo. |

After a reconnect, his position and heading start again from 0.

### Sensors

| Member | What it does |
|---|---|
| `Sensors` | The latest readings, or null while he is not connected. New ones arrive about 30 times a second. |
| `GetHazards()` | What keeps him from driving: `Edge`, `PickedUp`, `Falling` or `ContactLost`. |
| `IsBatteryLow` | True after 10 seconds below 3.5 V. His side lights then pulse red. |

`Sensors` has his battery voltage, charger, edge sensor, wheel speeds, head angle, arm height, position,
heading, tilt, acceleration and rotation. See `SensorState.cs`.

### Moving

| Member | Limits | What it does |
|---|---|---|
| `DriveDistance(mm, speed)` | | Drives straight. Negative is backward. The speed is Slow, Normal or Fast, or a number in mm/s. |
| `Turn(degrees, speed)` | | Turns on the spot. Positive is left. The speed works the same way. |
| `SetHeadAngle(degrees)` | -25 to 44.5 | 0 is level. |
| `SetArmHeight(mm)` | 32 to 92 | 32 is down. |
| `Drive(left, right)` | 150 forward, 40 backward | Sets the wheel speeds in mm/s, for steering by hand. Call it at least every 0.4 seconds, or he stops. |
| `React(reaction)` | | A short performance. See below. |
| `Stop()` | | Stops everything that moves, and ends any move or reaction. |

`DriveDistance` and `Turn` return a `MoveResult`: `IsComplete`, `Amount` (how far he really went) and
`Message`. `React` returns a `ReactionResult` with `IsComplete` and `Message`.

### Voice, eyes, screen and lights

| Member | What it does |
|---|---|
| `Say(text)` | Speaks. |
| `PlayChirp(chirp)` | Makes a short sound without words. |
| `VolumePercent` | 0 to 100. It starts at 5. |
| `Emotion` | How his eyes look, until it is changed. |
| `ShowText(text, seconds)` | Text on his screen instead of his eyes. Long text scrolls. Up to 300 characters. |
| `ShowIcon(icon, seconds)` | A symbol on his screen. |
| `ShowImage(image, seconds)` | Any picture, in black and white. His screen is 128 x 32. |
| `ShowEyes()` | Brings his eyes back right away. |
| `SetBackLights(color, effect)` | The three lights on his back. There is also a version with a color for each. |
| `SetSideLights(left, right, effect)` | The small red lights on his sides. |

Pictures and text stay for up to 60 seconds, to protect his screen.

### Camera

| Member | What it does |
|---|---|
| `TakePhoto()` | Waits for the next picture and returns it as a JPEG file, 320 x 240. |
| `LatestJpeg` | The newest picture, or null. This never waits. It is null for the first 3 seconds after connecting, because his first pictures are bad. |
| `IsHeadlightOn` | True while his infrared light is on, because it is too dark. |
| `TakePhotoWithDirection()` | A `Photo`: the JPEG file, and which way he was looking. |
| `ScanSides()` | Takes photos ahead, left and right, and turns back. Returns a `ScanResult`. |
| `ScanCircle()` | The same in a full circle, with 8 photos. |
| `ScanResult.DrawSheet()` | All photos in one JPEG file, with a ruler on each. `PhotoSheet.Draw` does the same for any photos. |
| `FindCube(cube)` | Turns until he sees that cube, or any if null, and faces it. Returns a `CubeSearchResult`. |
| `FindVisitor(kind)` | Turns until he sees a `Person`, `Cat` or `Dog`, or any of them if null, faces them and looks up at their face. Returns a `VisitorSearchResult`. |
| `WaitForVisitor(time, greet)` | Sits still until somebody comes into view. With `greet` he turns to them and does the `Greet` reaction. |
| `VisitorFinder.Find(jpeg, tilt)` | The people, cats and dogs in any photo, with their direction. |
| `PickUpCube(cube)` | Finds a cube, lines up, drives in while steering by his camera, lifts it, and checks that he has it. Returns a `CubeLiftResult`. |
| `PutDownCube()` | Lowers the cube, and backs away 60 mm. |
| `CubeFinder.Find(jpeg, tilt)` | The cubes in any photo, with direction and distance. |

He recognizes a cube by the symbol printed on it, so its battery can be empty. The symbols are
drawn as text in `CubeMarkers.cs`. In made-up test photos this works up to about 300 mm away, or
less if the cube is turned away from him.
With the real cubes he found all three, up to about 180 mm away. Further has not been tried.

`SeenCube.CanBePickedUp` is true if the bar on the side that he sees is at the bottom or top. If the
cube lies on its side, there is nothing for his arm to hold, no matter where he comes from.

The numbers that decide how he picks up a cube are at the top of `CubeLifter.cs`. He only says
that he has it after he has seen it in his arm (`CubeFinder.FindHeld`).

He recognizes people, cats and dogs with a small AI model that runs on this PC, so no photo is sent anywhere. The
first time, it downloads the model (about 40 MB) to `C:\AIModels\onnx-community\dfine_s_obj2coco-ONNX`. Set `ModelFile.Folder` to
use something else than `C:\AIModels`, before the first model is needed. He can't tell
one person from another. So somebody only counts as new after nobody of that kind was in view for a minute
(`VisitorLog.cs`). If he misses somebody or sees people who aren't there, change `MinScore` in `VisitorFinder.cs`.

The brightness adjusts by itself. In a dark room his infrared headlight comes on after a few seconds, and goes off
when there is enough light again. People can't see it. It only reaches things that are close, and colors are wrong.

### The lists

| List | Values |
|---|---|
| `Emotion` | Neutral, Happy, Excited, Sad, Angry, Surprised, Scared, Curious, Bored, Sleepy |
| `Reaction` | Nod, Greet, Laugh, Think, Sigh, Sneeze, FallAsleep, WakeUp |
| `Reaction`, with wheels | ShakeHead, HappyWiggle, Celebrate, Startled, Tantrum, LookAround, Sneak, Dizzy |
| `Chirp` | Greeting, Yes, No, Happy, Excited, Sad, Angry, Surprised, Curious, Thinking, Sleepy, Alert, Sneeze |
| `Visitor` | Person, Cat, Dog |
| `Cube` | Paperclip, Lamp, DeliSlicer |
| `Speed` | Slow, Normal, Fast. The numbers are in `Speeds.cs`, and the safety limits in `Reflexes.cs`. |
| `Icon` | Heart, Star, Smile, Question, Exclamation, Check, Cross, Music, Sleep, Thinking, Sun, LowBattery, Wifi |
| `LightEffect` | Steady, Blink, Pulse |

## Listener

Cozmo has no microphone, so this one uses the PC's. It works without Cozmo. The speech recognition
runs on this PC, and no sound is sent anywhere.

```csharp
using Cozmos.Library.Listening;

using Listener listener = new Listener();
listener.Start();
// ... somebody talks ...
string words = listener.Stop();
```

`ListenOnce(time)` waits for somebody to speak, and stops by itself when they go quiet. A television
in the room confuses it. The speech model is in `C:\AIModels\ggerganov\whisper.cpp`, and is downloaded
the first time if it is missing.

## Safety

`Reflexes.cs` checks every wheel command:

- He stops at an edge, when he is picked up, when he falls, and when contact is lost.
- After a danger, he does not start again by himself.
- **He cannot sense an edge behind him**, so he drives backward slowly. At an edge he may only back straight away from it.
- **He cannot sense obstacles** at all.
- **These checks run on the PC.** If the program crashes while he drives, or the Wi-Fi drops, he keeps going
  for about 5 seconds before he stops by himself. We measured this while he turned.
- On his charger, reactions leave out the wheels. `DriveDistance`, `Turn` and `Drive` do not.

## Making it your own

| To do this | Change this |
|---|---|
| Add or change a reaction | `Reactions/Reaction.cs` and `Reactions/ReactionScripts.cs`. Each one is a list of steps. |
| Change how an emotion looks | `Face/EyeStyle.cs` |
| Draw another symbol | `Face/Icon.cs` and `Face/IconPainter.cs` |
| Compose another chirp | `Speech/Chirp.cs` and `Speech/ChirpMaker.cs` |
| Send Cozmo a new kind of message | `Messages/MessageId.cs` and `Messages/Commands.cs` |

New reactions, emotions, chirps and icons show up in Cozmos.Cockpit and as tools in Cozmos.Chat by themselves.

Run the tests, which do not need Cozmo, with:

```powershell
dotnet test
```
