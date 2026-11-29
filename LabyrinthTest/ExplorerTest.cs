using Labyrinth.Build;
using Labyrinth.Crawl;

namespace LabyrinthTest.Crawl;
class ScriptedRandom(params int[] values) : Random
{
    private int _i;
    // Redéfinition de Next pour renvoyer des valeurs prédéfinies au lieu d'un tirage aléatoire
    public override int Next(int maxValue) => values[_i++];
}

[TestFixture]
public class ExplorerTest
{
    [Test]
    public void GetOutStopsWhenFacingOutside()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
        +-x+
        |  |
        |  |
        +--+
        """));
        var explorer = new Explorer(laby.NewCrawler(), new ScriptedRandom());

        Assert.That(explorer.GetOut(10), Is.True);
    }

    [Test]
    public void GetOutWalksWhenFirstChoiceIsZero()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
        +--+
        |  |
        | x|
        +--+
        """));
        var crawler = laby.NewCrawler();
        var explorer = new Explorer(crawler, new ScriptedRandom(0));

        var result = explorer.GetOut(1);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(crawler.Y, Is.EqualTo(1));
    }

    [Test]
    public void GetOutRaisesDirectionThenPositionEvents()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
        +---+
        |x  |
        +---+
        """));
        var explorer = new Explorer(laby.NewCrawler(), new ScriptedRandom(2, 0)); // droite, puis marche
        var directions = new List<CrawlingEventArgs>();
        var positions = new List<CrawlingEventArgs>();
        explorer.DirectionChanged += (_, e) => directions.Add(e);
        explorer.PositionChanged += (_, e) => positions.Add(e);

        explorer.GetOut(2);

        using var all = Assert.EnterMultipleScope();
        Assert.That(directions, Has.Count.EqualTo(1));
        Assert.That(directions[0].Direction, Is.EqualTo(Direction.East));
        Assert.That(positions, Has.Count.EqualTo(1));
        Assert.That((positions[0].X, positions[0].Y), Is.EqualTo((2, 1)));
    }
}
