using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Tiles;
using System.Text;

namespace Labyrinth
{
    public partial class Labyrinth
    {
        /// <summary>
        /// Labyrinth with walls, doors and collectable items.
        /// </summary>
        /// <param name="builder">Builder used to create the labyrinth.</param>
        /// <exception cref="ArgumentException">Thrown when string argument reveals inconsistent map sizes or characters with no starting position.</exception>
        /// <exception cref="NotSupportedException">Thrown for multiple doors (resp. key locations) before key locations (resp. doors).</exception>
        public Labyrinth(IBuilder builder)
        {
            (int, int)? start = null;
            void OnStart(object? sender, StartEventArgs e) => start = (e.X, e.Y);

            builder.StartPositionFound += OnStart;
            try { _tiles = builder.Build(); }
            finally { builder.StartPositionFound -= OnStart; }

            Width = _tiles.GetLength(0); Height = _tiles.GetLength(1);
            if (Width < 3 || Height < 3)
            {
                throw new ArgumentException("Labyrinth must be at least 3x3");
            }
            if (start is null)
            {
                throw new ArgumentException("Labyrinth must have at least one starting position marked with x");
            }
            _startPosition = start.Value;
        }

        /// <summary>
        /// Labyrinth width (number of columns).
        /// </summary>
        public int Width { get; private init; }

        /// <summary>
        /// Labyrinth height (number of rows).
        /// </summary>
        public int Height { get; private init; }

        /// <summary>
        /// An ascii representation of the labyrinth.
        /// </summary>
        /// <returns>Formatted string</returns>
        public override string ToString() => ToString(_tiles);

        public static string ToString(Tile[,] tiles)
        {
            var res = new StringBuilder();

            for (int y = 0; y < tiles.GetLength(1); y++)
            {
                for (int x = 0; x < tiles.GetLength(0); x++)
                {
                    res.Append(tiles[x, y] switch
                    {
                        Room => ' ',
                        Wall => '#',
                        Door => '/',
                        _ => throw new NotSupportedException("Unknown tile type")
                    });
                }
                res.AppendLine();
            }
            return res.ToString();
        }

        public ICrawler NewCrawler()
        {
            return new Crawler(_startPosition.Item1, _startPosition.Item2, _tiles);
        }
        
        private readonly Tile[,] _tiles;
        private readonly (int, int) _startPosition;
    }
}