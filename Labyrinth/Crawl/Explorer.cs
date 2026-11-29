using Labyrinth.Tiles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labyrinth.Crawl
{
    /// <summary>
    /// Explore le labyrinthe en faisant des déplacements aléatoires.
    /// </summary>
    /// <param name="crawler">Le crawler à controler.</param>
    /// <param name="rng">Générateur aléatoire (pour les tests).</param>
    public class Explorer(ICrawler crawler, Random? rng = null)
    {
        private readonly Random _rng = rng ?? new Random();

        public event EventHandler<CrawlingEventArgs>? PositionChanged;
        public event EventHandler<CrawlingEventArgs>? DirectionChanged;

        /// <summary>
        /// Effectue au plus n actions aléatoires (marche ou rotation),
        /// et s'arrête dès qu'une tuile Outside est en face du crawler.
        /// </summary>
        /// <param name="n">Nombre maximum d'actions.</param>
        /// <returns>true si le crawler est face à l'extérieur à la fin.</returns>
        public bool GetOut(int n)
        {
            for (int i = 0; i < n && crawler.FacingTile is not Outside; i++)
            {
                int choice = _rng.Next(3);

                if (choice == 0 && crawler.FacingTile.IsTraversable)
                {
                    crawler.Walk();
                    PositionChanged?.Invoke(this, Snapshot());
                }
                else
                {
                    if (choice == 1) crawler.Direction.TurnLeft();
                    else crawler.Direction.TurnRight();
                    DirectionChanged?.Invoke(this, Snapshot());
                }
            }
            return crawler.FacingTile is Outside;
        }
        private CrawlingEventArgs Snapshot() => new(crawler.X, crawler.Y, (Direction)crawler.Direction.Clone());

    }
}
