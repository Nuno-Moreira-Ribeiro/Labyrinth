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
}
