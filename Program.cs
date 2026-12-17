// STAR SWARM - an original terminal space shooter.
// This file is the entry point: it prepares the console, runs the game, and tidies up afterwards.

using StarSwarm;

const int FieldWidth = 120;   // columns the game uses
const int FieldHeight = 26;  // rows the game uses (window needs one extra row)
const string GoodbyeMessage = "Thanks for Playing STAR SWARM!";  // shown over the stars when you quit

// The game draws directly to a terminal window, so it can't run with redirected input/output.
if (Console.IsOutputRedirected || Console.IsInputRedirected)
{
    Console.WriteLine("Star Swarm needs a real terminal window. Run it with 'dotnet run' in a terminal.");
    return;
}

// Ctrl+C asks the game to quit cleanly instead of killing it (so the cursor gets restored).
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    Input.RequestQuit();
};

Console.Title = "Star Swarm";
Console.CursorVisible = false;
Console.Clear();

try
{
    new Game(FieldWidth, FieldHeight, GoodbyeMessage).Run();
}
finally
{
    Console.ResetColor();
    Console.Clear();
    Console.CursorVisible = true;
}
