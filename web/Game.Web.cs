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

    /// <summary>
    /// The grid can't change size in the middle of a game, and the game-over screen should stay readable.
    /// So it only changes on the title screen, or when the player taps to play again.
    /// </summary>
    public bool CanChangeSize => state == GameState.Title || (state == GameState.GameOver && Input.Start);

    /// <summary>True for one frame when the page should close (see starswarm.js).</summary>
    public bool AskToClose { get; private set; }

    // How long ago we asked the browser to close the page, or null if we didn't.
    double? closingSeconds;

    /// <summary>Moves the game forward and returns the new frame as text (see Renderer.Web.cs).</summary>
    public string NextFrame(double elapsed)
    {
        AskToClose = false;
        if (closingSeconds != null)
        {
            UpdateEndScreen(elapsed);
        }
        else
        {
            Advance(elapsed);
            if (!running) AfterGoodbye();
        }

        Draw();
        if (closingSeconds > 0.5) DrawEndScreen();   // still here? Then the browser didn't let us close
        return renderer.ToText();
    }

    /// <summary>The goodbye screen is done. Quitting on the title screen closes the game, otherwise we go to the title.</summary>
    void AfterGoodbye()
    {
        running = true;
        if (quitFromTitle)
        {
            AskToClose = true;
            closingSeconds = 0;
        }
        else
        {
            state = GameState.Title;
        }
    }

    /// <summary>
    /// Browsers don't always let a page close itself, for example in a tab where you visited other pages first.
    /// Then this screen stays up: Enter or a tap goes back to the title, and Q asks the browser again.
    /// </summary>
    void UpdateEndScreen(double elapsed)
    {
        closingSeconds += elapsed;
        starfield.Update(Math.Min(elapsed, 0.25));

        if (Input.Quit) AskToClose = true;
        if (Input.Start)
        {
            closingSeconds = null;
            state = GameState.Title;
        }
        Input.ClearPresses();
    }

    void DrawEndScreen()
    {
        renderer.TextCentered(height / 2 + 2, "You can close the game now", ConsoleColor.White);
        renderer.TextCentered(height / 2 + 5, Input.TouchScreen ? "TAP = back to the menu" : "ENTER = back to the menu", ConsoleColor.Gray);
    }

    /// <summary>Pauses when the player switches to another tab or app.</summary>
    public void PauseIfPlaying()
    {
        if (state == GameState.Playing) state = GameState.Paused;
    }
}
