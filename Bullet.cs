namespace StarSwarm;

/// <summary>A single shot. Player shots fly up, enemy shots fly down.</summary>
public class Bullet
{
    public readonly int X;
    public double Y;
    public double PrevY;               // where it was last frame
    public readonly double SpeedY;     // rows per second (negative = up)
    public readonly bool FromPlayer;
    public bool Alive = true;

    public Bullet(int x, double y, double speedY, bool fromPlayer)
    {
        X = x;
        Y = y;
        PrevY = y;
        SpeedY = speedY;
        FromPlayer = fromPlayer;
    }

    public int Row => (int)Math.Round(Y);

    public void Update(double dt)
    {
        PrevY = Y;
        Y += SpeedY * dt;
    }

    /// <summary>
    /// Did this bullet touch a target this frame? Bullets can move more than one row per frame,
    /// so we check every row between last frame's position and this one ("swept" collision).
    /// </summary>
    public bool Hits(int left, int width, int row)
    {
        if (X < left || X >= left + width) return false;
        int top = (int)Math.Round(Math.Min(PrevY, Y));
        int bottom = (int)Math.Round(Math.Max(PrevY, Y));
        return row >= top && row <= bottom;
    }
}
