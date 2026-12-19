namespace StarSwarm;

/// <summary>
/// Browser-only part of Input. The browser tells us when a key goes down or up,
/// and where a finger (or the mouse) is touching.
/// </summary>
public static partial class Input
{
    const double FingerGap = 3;   // rows between the finger and the ship, so the finger doesn't cover it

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

    /// <summary>Steers to the finger and keeps firing until TouchEnd.</summary>
    public static void TouchMove(double column, double row)
    {
        TargetX = column;
        TargetY = TouchScreen ? row - FingerGap : row;   // a mouse pointer is small, so it needs no gap
        UpdateHeld();
    }

    public static void TouchEnd()
    {
        TargetX = null;
        TargetY = null;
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
        Up = heldKeys.Contains("arrowup") || heldKeys.Contains("w");
        Down = heldKeys.Contains("arrowdown") || heldKeys.Contains("s");
        Fire = heldKeys.Contains(" ") || TargetX != null;   // touching the screen fires by itself
    }
}
