namespace StarSwarm;

/// <summary>
/// Browser-only part of Input. The browser tells us when a key goes down or up,
/// and where a finger (or the mouse) is touching.
/// </summary>
public static partial class Input
{
    static readonly HashSet<string> heldKeys = new();

    public static void KeyDown(string key)
    {
        // Add returns false if the key was already down, so holding P doesn't pause over and over.
        if (!heldKeys.Add(key)) return;

        if (key == "enter") Start = true;
        if (key == "p") Pause = true;
        if (key is "q" or "escape") Quit = true;
        UpdateHeld();
    }

    public static void KeyUp(string key)
    {
        heldKeys.Remove(key);
        UpdateHeld();
    }

    /// <summary>A finger touched the screen: start the game if it's waiting, and steer to the finger.</summary>
    public static void TouchStart(double column)
    {
        Start = true;
        TouchMove(column);
    }

    public static void TouchMove(double column)
    {
        TargetX = column;
        UpdateHeld();
    }

    public static void TouchEnd()
    {
        TargetX = null;
        UpdateHeld();
    }

    /// <summary>Lets go of everything, for when the player switches to another tab or app.</summary>
    public static void ReleaseAll()
    {
        heldKeys.Clear();
        TouchEnd();
    }

    static void UpdateHeld()
    {
        Left = heldKeys.Contains("arrowleft") || heldKeys.Contains("a");
        Right = heldKeys.Contains("arrowright") || heldKeys.Contains("d");
        Fire = heldKeys.Contains(" ") || TargetX != null;   // touching the screen fires by itself
    }
}
