namespace StarSwarm;

/// <summary>
/// What the player is pressing right now. The game only reads these values;
/// each version fills them in its own way (Input.Console.cs reads the keyboard,
/// the web version gets keys and touches from the browser).
/// </summary>
public static partial class Input
{
    // True while the key is held down.
    public static bool Left, Right, Fire;

    // True after the key was pressed, until the game has handled it (see ClearPresses).
    public static bool Start, Pause, Quit;

    /// <summary>
    /// Touch/mouse steering: the screen column under the player's finger,
    /// or null when nobody is touching the screen.
    /// </summary>
    public static double? TargetX;

    /// <summary>True on phones and tablets, so the game shows "tap" instead of "press Enter".</summary>
    public static bool TouchScreen;

    /// <summary>Called after the game has reacted to the one-time presses.</summary>
    public static void ClearPresses()
    {
        Start = false;
        Pause = false;
        Quit = false;
    }

    public static void RequestQuit() => Quit = true;
}
