namespace Cozmos.Library.Vision
{
    /// <summary>A drawing of a marker, turned and mirrored in every way that it can appear.</summary>
    public class Symbol
    {
        private readonly Cube _cube;
        private readonly List<string[]> _uprightViews = new List<string[]>();
        private readonly List<string[]> _otherViews = new List<string[]>();

        /// <param name="cube">The cube that it is on.</param>
        /// <param name="drawing">
        /// Square, with # for black, . for white, L and R for the halves of the bar, and ? for anything.
        /// </param>
        public Symbol(Cube cube, string drawing)
        {
            _cube = cube;
            bool hasBar = drawing.Contains('L');
            AddViews(drawing.Replace('L', '#').Replace('R', '?'), hasBar);
            if (hasBar)
            {
                AddViews(drawing.Replace('L', '?').Replace('R', '#'), hasBar);
            }
        }

        private void AddViews(string drawing, bool hasBar)
        {
            string[] view = drawing.ReplaceLineEndings("\n").Split('\n');
            for (int quarterTurns = 0; quarterTurns < 4; quarterTurns++)
            {
                // After one or three quarter turns, the bar is on the left or on the right.
                bool isUpright = hasBar && quarterTurns % 2 == 0;
                List<string[]> views = isUpright ? _uprightViews : _otherViews;
                views.Add(view);
                views.Add(Mirror(view));
                view = TurnRight(view);
            }
        }

        /// <summary>How well it matches a picture. It does not matter how bright the picture is.</summary>
        public CubeMatch Compare(float[,] picture)
        {
            float upright = _uprightViews.Select(view => Compare(view, picture)).DefaultIfEmpty(-1).Max();
            float other = _otherViews.Max(view => Compare(view, picture));
            return new CubeMatch(_cube, upright > other, Math.Max(upright, other));
        }

        /// <summary>
        /// The correlation between the two: 1 if the picture is dark exactly where the drawing is, and
        /// about 0 if they have nothing to do with each other.
        /// </summary>
        private static float Compare(string[] view, float[,] picture)
        {
            List<float> expected = new List<float>();
            List<float> actual = new List<float>();
            for (int row = 0; row < view.Length; row++)
            {
                for (int column = 0; column < view.Length; column++)
                {
                    // The black square itself is left out, since anything square would match it.
                    bool isInside = Math.Min(row, column) >= 3 && Math.Max(row, column) < view.Length - 3;
                    if (isInside && view[row][column] != '?')
                    {
                        expected.Add(view[row][column] == '#' ? 0 : 1);
                        actual.Add(picture[row, column]);
                    }
                }
            }

            float expectedMean = expected.Average();
            float actualMean = actual.Average();
            float both = 0;
            float expectedSpread = 0;
            float actualSpread = 0;
            for (int i = 0; i < expected.Count; i++)
            {
                float a = expected[i] - expectedMean;
                float b = actual[i] - actualMean;
                both += a * b;
                expectedSpread += a * a;
                actualSpread += b * b;
            }
            return actualSpread == 0 ? 0 : both / MathF.Sqrt(expectedSpread * actualSpread);
        }

        private static string[] Mirror(string[] view)
        {
            return view.Select(row => new string(row.Reverse().ToArray())).ToArray();
        }

        private static string[] TurnRight(string[] view)
        {
            return Enumerable.Range(0, view.Length)
                .Select(column => new string(view.Reverse().Select(row => row[column]).ToArray()))
                .ToArray();
        }
    }
}
