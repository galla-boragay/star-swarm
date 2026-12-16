namespace StarSwarm;

/// <summary>A short animation where something blew up.</summary>
public class Explosion
{
    readonly int x, y;
    readonly bool big;     // the player's explosion is bigger and lasts longer
    double age;

    public Explosion(int x, int y, bool big = false)
    {
        this.x = x;
        this.y = y;
        this.big = big;
    }

    public bool Done => age >= (big ? 1.2 : 0.45);

    public void Update(double dt) => age += dt;

    public void Draw(Renderer r)
    {
        if (!big)
        {
            if (age < 0.15) r.Text(x, y, "***", ConsoleColor.Yellow);
            else if (age < 0.3) r.Text(x, y, "* *", ConsoleColor.Red);
            else r.Text(x, y, ". .", ConsoleColor.DarkRed);
            return;
        }

        bool flash = (int)(age * 8) % 2 == 0;
        ConsoleColor color = age < 0.8 ? (flash ? ConsoleColor.Yellow : ConsoleColor.Red) : ConsoleColor.DarkRed;
        if (age < 0.8)
        {
            r.Text(x, y - 1, flash ? "\\|/" : " * ", color);
            r.Text(x, y, flash ? "-*-" : "* *", color);
            r.Text(x, y + 1, flash ? "/|\\" : " * ", color);
        }
        else
        {
            r.Text(x, y, ". .", color);
        }
    }
}
