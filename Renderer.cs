using System.Text;

namespace StarSwarm;

/// <summary>
/// Draws the game without flicker using a "double buffer":
/// everything is first drawn into an in-memory grid of characters and colors,
/// then Present() copies that grid to the console in one go.
/// Rows that didn't change since the last frame are skipped to keep it fast.
/// </summary>
public class Renderer
{
    public readonly int Width;
    public readonly int Height;

    readonly char[,] chars;
    readonly ConsoleColor[,] colors;
    string?[] previousRows;          // what each row looked like last frame
    int lastWindowWidth = -1, lastWindowHeight = -1;
    bool tooSmallMessageShown;

    public Renderer(int width, int height)
    {
        Width = width;
        Height = height;
        chars = new char[width, height];
        colors = new ConsoleColor[width, height];
        previousRows = new string?[height];
    }

    /// <summary>Wipes the in-memory grid so a new frame can be drawn.</summary>
    public void Clear()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                chars[x, y] = ' ';
                colors[x, y] = ConsoleColor.Gray;
            }
    }

    /// <summary>Puts one character on the grid. Anything off-screen is ignored.</summary>
    public void Put(int x, int y, char c, ConsoleColor color)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        chars[x, y] = c;
        colors[x, y] = color;
    }

    public void Text(int x, int y, string text, ConsoleColor color)
    {
        for (int i = 0; i < text.Length; i++)
            Put(x + i, y, text[i], color);
    }

    public void TextCentered(int y, string text, ConsoleColor color) =>
        Text((Width - text.Length) / 2, y, text, color);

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
