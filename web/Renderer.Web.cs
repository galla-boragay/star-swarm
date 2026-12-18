namespace StarSwarm;

/// <summary>Browser-only part of the Renderer: turns the grid into text that JavaScript can paint.</summary>
public partial class Renderer
{
    /// <summary>
    /// Returns every character, row by row, followed by every color in the same order.
    /// Colors are letters: 'A' is ConsoleColor 0 (Black), 'B' is 1 (DarkBlue), and so on.
    /// </summary>
    public string ToText()
    {
        int cells = Width * Height;
        var text = new char[cells * 2];
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                int i = y * Width + x;
                text[i] = chars[x, y];
                text[cells + i] = (char)('A' + (int)colors[x, y]);
            }
        return new string(text);
    }
}
