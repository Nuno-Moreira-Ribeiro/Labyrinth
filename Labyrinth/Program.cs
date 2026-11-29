using Labyrinth.Build;
using Labyrinth.Crawl;

var laby = new Labyrinth.Labyrinth(new AsciiParser("""
    +-----+
    |x   k|
    |     |
    |     |
    +-/---+
    """));
var crawler = laby.NewCrawler();
var explorer = new Explorer(crawler);

Console.Clear();
Console.CursorVisible = false;
Console.Write(laby.ToString());

var (lastX, lastY) = (crawler.X, crawler.Y);
Draw(crawler.X, crawler.Y, crawler.Direction);

explorer.PositionChanged += (_, e) =>
{
    Console.SetCursorPosition(lastX, lastY);
    Console.Write(' ');
    (lastX, lastY) = (e.X, e.Y);
    Draw(e.X, e.Y, e.Direction);
};
explorer.DirectionChanged += (_, e) => Draw(e.X, e.Y, e.Direction);

explorer.GetOut(200);

Console.SetCursorPosition(0, 7);
Console.CursorVisible = true;

static void Draw(int x, int y, Direction d)
{
    Console.SetCursorPosition(x, y);
    Console.Write(d switch
    {
        { DeltaX: 0, DeltaY: -1 } => '^',
        { DeltaX: 1, DeltaY: 0 } => '>',
        { DeltaX: 0, DeltaY: 1 } => 'v',
        _ => '<'
    });
    Thread.Sleep(150);
}