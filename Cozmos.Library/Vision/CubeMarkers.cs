using OpenCvSharp;

namespace Cozmos.Library.Vision
{
    /// <summary>
    /// What the markers on the cubes look like. Each cube has one symbol. On its sides there is a bar
    /// below it, and on its top and bottom there is none. Some sides show the symbol as in a mirror.
    /// </summary>
    public static class CubeMarkers
    {
        /// <summary>The width and height of a straightened marker, in pixels.</summary>
        public const int PictureSize = 96;

        /// <summary>The width and height of the drawings below, in characters.</summary>
        private const int GridSize = 24;

        /// <summary>How well a marker has to match, where 1 is perfect.</summary>
        private const float MinScore = 0.6f;

        /// <summary>How much better it has to match than the other two cubes.</summary>
        private const float MinLead = 0.1f;

        /// <summary>
        /// # is black and . is white. L and R are the two halves of the bar: one is black and the other
        /// is an empty box, and it differs from side to side which one. ? can be either. The first drawing
        /// of each cube is a side, and the second one is the bottom.
        /// </summary>
        private static readonly Symbol[] Symbols =
        {
            new Symbol(Cube.Paperclip, """
                ########################
                ########################
                ########################
                ###??????????????????###
                ###?................?###
                ###?....##.###......?###
                ###?...####.###.....?###
                ###?..##..##.###....?###
                ###?.##....##.###...?###
                ###?.##....###.###..?###
                ###?..##.######.###.?###
                ###?...##.######.##.?###
                ###?....##.###..###.?###
                ###?.....##.###.##..?###
                ###?......##.####...?###
                ###?......###.##....?###
                ###?........##......?###
                ###??LLLLLLLRRRRRRR??###
                ###??LLLLLLLRRRRRRR??###
                ###??????????????????###
                ###??????????????????###
                ########################
                ########################
                ########################
                """),
            new Symbol(Cube.Paperclip, """
                ########################
                ########################
                ########################
                ###??????????????????###
                ###?................?###
                ###?................?###
                ###?.......#........?###
                ###?......##.####...?###
                ###?.....##.######..?###
                ###?....##.###..##..?###
                ###?...##.###....##.?###
                ###?.###.######.##..?###
                ###?.##.######.##...?###
                ###?.##...###.###...?###
                ###?.###..##.###....?###
                ###?..#####.###.....?###
                ###?...###.###......?###
                ###?......###.......?###
                ###?................?###
                ###?................?###
                ###??????????????????###
                ########################
                ########################
                ########################
                """),
            new Symbol(Cube.Lamp, """
                ########################
                ########################
                ########################
                ###??????????????????###
                ###?................?###
                ###?.....###.###....?###
                ###?....#########...?###
                ###?...##..##..###..?###
                ###?..##..##....###.?###
                ###?.##..##...#####.?###
                ###?.###..##.######.?###
                ###?..###..##..###..?###
                ###?...###..#####...?###
                ###?....###..###....?###
                ###?.....###..#.....?###
                ###?......###.......?###
                ###?.......#........?###
                ###??LLLLLLLRRRRRRR??###
                ###??LLLLLLLRRRRRRR??###
                ###??????????????????###
                ###??????????????????###
                ########################
                ########################
                ########################
                """),
            new Symbol(Cube.Lamp, """
                ########################
                ########################
                ########################
                ###??????????????????###
                ###?................?###
                ###?................?###
                ###?.....##..##.....?###
                ###?....########....?###
                ###?...##.####.##...?###
                ###?..##...###..##..?###
                ###?.##.....###..##.?###
                ###?.######..##..##.?###
                ###?..#####.##..###.?###
                ###?..###..##..###..?###
                ###?...#####..###...?###
                ###?....###..###....?###
                ###?........###.....?###
                ###?.......###......?###
                ###?................?###
                ###?................?###
                ###??????????????????###
                ########################
                ########################
                ########################
                """),
            new Symbol(Cube.DeliSlicer, """
                ########################
                ########################
                ########################
                ###??????????????????###
                ###?................?###
                ###?....#...........?###
                ###?...####....##...?###
                ###?..##.##....##...?###
                ###?..##..##..##....?###
                ###?...####.#####...?###
                ###?.#..######..##..?###
                ###?.##..####....##.?###
                ###?..##..###....##.?###
                ###?..###..###..###.?###
                ###?...###..######..?###
                ###?...####..####...?###
                ###?..##.###..##....?###
                ###??LLLLLLLRRRRRRR??###
                ###??LLLLLLLRRRRRRR??###
                ###??????????????????###
                ###??????????????????###
                ########################
                ########################
                ########################
                """),
            new Symbol(Cube.DeliSlicer, """
                ########################
                ########################
                ########################
                ###??????????????????###
                ###?................?###
                ###?................?###
                ###?...........#....?###
                ###?...#.....####...?###
                ###?...##...###.##..?###
                ###?....##..##..##..?###
                ###?...####..####...?###
                ###?..##..######..#.?###
                ###?.###...####..##.?###
                ###?.##....###..###.?###
                ###?.###...##..###..?###
                ###?..###.##..###...?###
                ###?...####..####...?###
                ###?....##..###.##..?###
                ###?................?###
                ###?................?###
                ###??????????????????###
                ########################
                ########################
                ########################
                """)
        };

        /// <param name="marker">Straightened, in shades of gray, and PictureSize wide and high.</param>
        /// <returns>The cube that it is on, or null if it is something else.</returns>
        public static CubeMatch? Recognize(Mat marker)
        {
            float[,] grid = Shrink(marker);
            CubeMatch[] best = Symbols
                .Select(symbol => symbol.Compare(grid))
                .GroupBy(match => match.Cube)
                .Select(same => same.MaxBy(match => match.Score)!)
                .OrderByDescending(match => match.Score)
                .ToArray();

            bool isClear = best[0].Score >= MinScore && best[0].Score - best[1].Score >= MinLead;
            return isClear ? best[0] : null;
        }

        /// <summary>Shrinks it to one number for each character of the drawings.</summary>
        private static float[,] Shrink(Mat marker)
        {
            using Mat small = new Mat();
            Cv2.Resize(marker, small, new Size(GridSize, GridSize), 0, 0, InterpolationFlags.Area);
            float[,] grid = new float[GridSize, GridSize];
            for (int row = 0; row < GridSize; row++)
            {
                for (int column = 0; column < GridSize; column++)
                {
                    grid[row, column] = small.At<byte>(row, column);
                }
            }
            return grid;
        }
    }
}
