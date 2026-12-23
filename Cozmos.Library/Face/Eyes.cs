namespace Cozmos.Library.Face
{
    /// <summary>
    /// Brings Cozmo's eyes to life. They blink and glance around by themselves, in a way that
    /// fits his emotion. Ask for one picture per frame, 30 times a second.
    /// </summary>
    public class Eyes
    {
        private const int FramesPerSecond = FramePlayer.FramesPerSecond;

        /// <summary>How long it takes to change from one emotion to another.</summary>
        private const int FramesToChange = 10;

        private const int FramesPerBounce = 14;

        private readonly Random _random;

        /// <summary>The app changes this from another thread. The next frame picks it up.</summary>
        private volatile Emotion _emotion;

        // Changing from one emotion to another.
        private Emotion _shownEmotion;
        private EyeStyle _oldStyle = EyeStyle.Get(Emotion.Neutral);
        private EyeStyle _newStyle = EyeStyle.Get(Emotion.Neutral);
        private EyeStyle _style = EyeStyle.Get(Emotion.Neutral);
        private int _framesChanged = FramesToChange;

        private int _framesUntilBlink;
        private int _blinkFrame;
        private int _framesUntilGlance;
        private int _bounceFrame;
        private int _lookX;
        private int _lookY;
        private int _targetX;
        private int _targetY;

        public Eyes(Random random)
        {
            _random = random;
            PlanNextBlink();
            PlanNextGlance();
        }

        public Emotion Emotion
        {
            get { return _emotion; }
            set { _emotion = value; }
        }

        public ScreenImage DrawNextFrame()
        {
            UpdateStyle();
            float openness = NextBlinkFrame();
            MoveGaze();

            _bounceFrame++;
            float bounce = _style.Bounce * MathF.Sin(2 * MathF.PI * _bounceFrame / FramesPerBounce);
            int lookY = _lookY + (int)MathF.Round(_style.LookDown + bounce);
            return EyePainter.Draw(_style, openness, _lookX, lookY);
        }

        private void UpdateStyle()
        {
            Emotion emotion = _emotion;
            if (emotion != _shownEmotion)
            {
                _shownEmotion = emotion;
                _oldStyle = _style;
                _newStyle = EyeStyle.Get(emotion);
                _framesChanged = 0;

                // Start moving in the new way at once.
                _style = EyeStyle.Blend(_oldStyle, _newStyle, 0);
                PlanNextBlink();
                _framesUntilGlance = 0;
            }

            if (_framesChanged < FramesToChange)
            {
                _framesChanged++;
                _style = EyeStyle.Blend(_oldStyle, _newStyle, (float)_framesChanged / FramesToChange);
            }
        }

        /// <summary>Returns how open the eyes are, from 0 (closed) to 1 (open).</summary>
        private float NextBlinkFrame()
        {
            if (_framesUntilBlink > 0)
            {
                _framesUntilBlink--;
                return 1;
            }

            // From 1 at the start of the blink, to 0 halfway, and back to 1 at the end.
            float blinkFrames = _style.BlinkSeconds * FramesPerSecond;
            float fromMiddle = Math.Abs(2 * (_blinkFrame + 0.5f) / blinkFrames - 1);
            _blinkFrame++;
            if (_blinkFrame >= blinkFrames)
            {
                PlanNextBlink();
            }

            // This keeps them fully closed for the middle third.
            return Math.Clamp((fromMiddle - 0.33f) / 0.6f, 0, 1);
        }

        private void PlanNextBlink()
        {
            _blinkFrame = 0;
            _framesUntilBlink = RandomFrames(_style.MinSecondsBetweenBlinks, _style.MaxSecondsBetweenBlinks);
        }

        private void PlanNextGlance()
        {
            _framesUntilGlance = RandomFrames(_style.MinSecondsBetweenGlances, _style.MaxSecondsBetweenGlances);
        }

        private int RandomFrames(float minSeconds, float maxSeconds)
        {
            return (int)(float.Lerp(minSeconds, maxSeconds, _random.NextSingle()) * FramesPerSecond);
        }

        private void MoveGaze()
        {
            _framesUntilGlance--;
            if (_framesUntilGlance <= 0)
            {
                _targetX = _random.Next(-_style.GlanceDistance, _style.GlanceDistance + 1);
                _targetY = _random.Next(-3, 4);
                PlanNextGlance();
            }

            _lookX = MoveToward(_lookX, _targetX, _style.GlanceSpeed);
            _lookY = MoveToward(_lookY, _targetY, 1);
        }

        private static int MoveToward(int current, int target, int maxStep)
        {
            return current + Math.Clamp(target - current, -maxStep, maxStep);
        }
    }
}
