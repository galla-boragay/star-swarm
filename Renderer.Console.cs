using System.Text;

namespace StarSwarm;

/// <summary>
/// Terminal-only part of the Renderer: copies the in-memory grid to the console.
/// Rows that didn't change since the last frame are skipped to keep it fast and flicker-free.
/// </summary>
public partial class Renderer
{
    string?[]? previousRows;         // what each row looked like last frame
    int lastWindowWidth = -1, lastWindowHeight = -1;
    bool tooSmallMessageShown;

    /// <summary>
    /// Checks the console window. If it was resized we redraw everything;
    /// if it's too small we show a message and return false.
    /// </summary>
    public bool PrepareWindow()
    {
        int w = Console.WindowWidth, h = Console.WindowHeight;
        if (w != lastWindowWidth || h != lastWindowHeight)
        {
            lastWindowWidth = w;
            lastWindowHeight = h;
            Console.ResetColor();
            Console.Clear();
            Console.CursorVisible = false;
            previousRows = new string?[Height];
            tooSmallMessageShown = false;
        }

        if (w < Width || h < Height + 1)
        {
            if (!tooSmallMessageShown)
            {
                Console.SetCursorPosition(0, 0);
                Console.Write($"Make this window bigger: need {Width}x{Height + 1}, now {w}x{h}.");
                tooSmallMessageShown = true;
            }
            return false;
        }
        return true;
    }

    /// <summary>Copies the in-memory grid to the console.</summary>
    public void Present()
    {
        previousRows ??= new string?[Height];
        var run = new StringBuilder(Width);
        var signature = new StringBuilder(Width * 2);

        try
        {
            for (int y = 0; y < Height; y++)
            {
                // Build a text "fingerprint" of this row so we can skip unchanged rows.
                signature.Clear();
                for (int x = 0; x < Width; x++)
                {
                    signature.Append(chars[x, y]);
                    signature.Append((char)('A' + (int)colors[x, y]));
                }
                string rowSignature = signature.ToString();
                if (rowSignature == previousRows[y]) continue;
                previousRows[y] = rowSignature;

                // Write the row as "runs" of characters that share a color.
                Console.SetCursorPosition(0, y);
                int start = 0;
                while (start < Width)
                {
                    ConsoleColor color = colors[start, y];
                    run.Clear();
                    int x = start;
                    while (x < Width && (colors[x, y] == color || chars[x, y] == ' '))
                    {
                        run.Append(chars[x, y]);
                        x++;
                    }
                    Console.ForegroundColor = color;
                    Console.Write(run.ToString());
                    start = x;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or ArgumentOutOfRangeException)
        {
            // The window changed size mid-draw. Forget what's on screen and redraw next frame.
            previousRows = new string?[Height];
        }
    }
}
