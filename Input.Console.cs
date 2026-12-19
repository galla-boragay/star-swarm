using System.Runtime.InteropServices;

namespace StarSwarm;

/// <summary>
/// Terminal-only part of Input: reads the keyboard once per frame.
/// - Held keys (move, fire) use Windows' GetAsyncKeyState, so holding a key moves smoothly.
///   (A normal console only repeats a held key after a short delay, which feels sluggish.)
/// - One-time presses (Enter, P, Q) come from the regular console key buffer.
/// </summary>
public static partial class Input
{
    const int VK_SPACE = 0x20, VK_LEFT = 0x25, VK_UP = 0x26, VK_RIGHT = 0x27, VK_DOWN = 0x28;
    const int VK_A = 0x41, VK_D = 0x44, VK_S = 0x53, VK_W = 0x57;

    // Fallback for non-Windows terminals: treat a key as held for a few frames after each press.
    const int HoldFrames = 4;
    static int leftHold, rightHold, upHold, downHold, fireHold;

    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int virtualKey);

    static bool IsDown(int virtualKey) => (GetAsyncKeyState(virtualKey) & 0x8000) != 0;

    public static void Update()
    {
        bool tapLeft = false, tapRight = false, tapUp = false, tapDown = false, tapFire = false;

        // Empty the key buffer so keys don't pile up (or get printed on screen).
        while (Console.KeyAvailable)
        {
            switch (Console.ReadKey(intercept: true).Key)
            {
                case ConsoleKey.LeftArrow: case ConsoleKey.A: tapLeft = true; break;
                case ConsoleKey.RightArrow: case ConsoleKey.D: tapRight = true; break;
                case ConsoleKey.UpArrow: case ConsoleKey.W: tapUp = true; break;
                case ConsoleKey.DownArrow: case ConsoleKey.S: tapDown = true; break;
                case ConsoleKey.Spacebar: tapFire = true; break;
                case ConsoleKey.Enter: Start = true; break;
                case ConsoleKey.P: Pause = true; break;
                case ConsoleKey.Q: case ConsoleKey.Escape: Quit = true; break;
            }
        }

        if (OperatingSystem.IsWindows())
        {
            Left = tapLeft || IsDown(VK_LEFT) || IsDown(VK_A);
            Right = tapRight || IsDown(VK_RIGHT) || IsDown(VK_D);
            Up = tapUp || IsDown(VK_UP) || IsDown(VK_W);
            Down = tapDown || IsDown(VK_DOWN) || IsDown(VK_S);
            Fire = tapFire || IsDown(VK_SPACE);
        }
        else
        {
            leftHold = tapLeft ? HoldFrames : Math.Max(0, leftHold - 1);
            rightHold = tapRight ? HoldFrames : Math.Max(0, rightHold - 1);
            upHold = tapUp ? HoldFrames : Math.Max(0, upHold - 1);
            downHold = tapDown ? HoldFrames : Math.Max(0, downHold - 1);
            fireHold = tapFire ? HoldFrames : Math.Max(0, fireHold - 1);
            Left = leftHold > 0;
            Right = rightHold > 0;
            Up = upHold > 0;
            Down = downHold > 0;
            Fire = fireHold > 0;
        }
    }
}
