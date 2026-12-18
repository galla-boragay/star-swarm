namespace StarSwarm;

/// <summary>
/// The screen as an in-memory grid of characters and colors (a "double buffer").
/// The game draws everything here first; then each version shows the grid its own way:
/// Renderer.Console.cs writes it to the terminal, the web version paints it on a canvas.
/// </summary>
public partial class Renderer
{
    public readonly int Width;
    public readonly int Height;

    readonly char[,] chars;
    readonly ConsoleColor[,] colors;

    public Renderer(int width, int height)
    {
        Width = width;
        Height = height;
        chars = new char[width, height];
        colors = new ConsoleColor[width, height];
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
}
