namespace StarSwarm;

/// <summary>
/// Browser-only part of Game. There is no loop here: the browser asks for a new frame
/// about 60 times per second, and each time we move the game forward and draw it.
/// </summary>
public partial class Game
{
    const string Tagline = "an original retro space shooter";

    /// <summary>The best score so far. Home.razor carries it over when the screen layout changes.</summary>
    public int HighScore
    {
        get => highScore;
        set => highScore = value;
    }

    /// <summary>True in the middle of a game (also while it's paused).</summary>
    public bool InProgress => state is GameState.Playing or GameState.Paused;

    /// <summary>Moves the game forward and returns the new frame as text (see Renderer.Web.cs).</summary>
    public string NextFrame(double elapsed)
    {
        Advance(elapsed);

        // A web page can't close itself, so after the goodbye screen we go back to the title.
        if (!running)
        {
            running = true;
            state = GameState.Title;
        }

        Draw();
        return renderer.ToText();
    }

    /// <summary>Pauses when the player switches to another tab or app.</summary>
    public void PauseIfPlaying()
    {
        if (state == GameState.Playing) state = GameState.Paused;
    }
}
