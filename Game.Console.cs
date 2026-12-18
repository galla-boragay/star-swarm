using System.Diagnostics;

namespace StarSwarm;

/// <summary>
/// Terminal-only part of Game: the main loop.
/// Read input -> update the world -> draw a frame, about 30 times per second.
/// </summary>
public partial class Game
{
    const string Tagline = "an original terminal space shooter";

    public void Run()
    {
        var clock = Stopwatch.StartNew();
        double last = clock.Elapsed.TotalSeconds;

        while (running)
        {
            double now = clock.Elapsed.TotalSeconds;
            double elapsed = now - last;
            last = now;

            Input.Update();
            Advance(elapsed);

            if (renderer.PrepareWindow())
            {
                Draw();
                renderer.Present();
            }
            else if (state == GameState.Playing)
            {
                state = GameState.Paused;   // window too small: pause
            }

            double wait = Dt - accumulated;
            if (wait > 0.002) Thread.Sleep((int)(wait * 1000));
        }
    }
}
