namespace StarSwarm;

/// <summary>
/// The on-screen buttons for phones and tablets, which have no P or Q key.
/// They are drawn as text on the grid, like everything else in the game.
/// </summary>
public partial class Game
{
    const string PauseButton = "[ PAUSE ]", ResumeButton = "[ RESUME ]", QuitButton = "[ QUIT ]";

    // Under the score during a game. The title screen has no score, so there it can sit higher.
    int ButtonRow => state == GameState.Title ? 1 : 3;

    int QuitColumn => width - Margin - QuitButton.Length;

    // The goodbye screen shows only its message.
    bool ShowButtons => Input.TouchScreen && state != GameState.Goodbye;

    void DrawButtons()
    {
        if (!ShowButtons) return;

        if (state == GameState.Playing) renderer.Text(Margin, ButtonRow, PauseButton, ConsoleColor.Gray);
        if (state == GameState.Paused) renderer.Text(Margin, ButtonRow, ResumeButton, ConsoleColor.White);
        renderer.Text(QuitColumn, ButtonRow, QuitButton, ConsoleColor.Gray);
    }

    /// <summary>
    /// A finger tapped this spot. Presses the button there, or "start" if there is no button.
    /// Returns true if the finger may steer the ship, so false for buttons.
    /// </summary>
    public bool Tap(double column, double row)
    {
        // Fingers are bigger than letters: one row above and below, and 2 columns beside the button, count too.
        bool onButtonRow = ShowButtons && Math.Abs(Math.Floor(row) - ButtonRow) <= 1;

        if (onButtonRow && column >= QuitColumn - 2)
        {
            Input.Quit = true;
            return false;
        }

        bool hasPauseButton = state is GameState.Playing or GameState.Paused;
        if (onButtonRow && hasPauseButton && column < Margin + ResumeButton.Length + 2)
        {
            Input.Pause = true;   // pauses, or continues if the game was already paused
            return false;
        }

        Input.Start = true;
        return true;
    }
}
