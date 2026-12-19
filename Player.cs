namespace StarSwarm;

/// <summary>The player's ship: moves in all four directions and fires upward.</summary>
public class Player
{
    public const int Width = 3;
    const double Speed = 30;            // columns per second
    const double TouchSpeed = 60;       // columns per second when chasing a finger
    const double RowsPerColumn = 0.5;   // a letter is twice as tall as wide, so half as many rows looks equally fast
    const double FireCooldown = 0.22;   // seconds between shots
    const double RespawnShield = 4.0;   // seconds of invulnerability after respawning

    public double X, Y;
    public int PrevRow;                 // the row it was on one step ago
    public bool Alive = true;
    public double Invulnerable;         // seconds of shield left

    readonly int fieldWidth, topRow, bottomRow;   // the ship stays between these rows
    double cooldown;

    public Player(int fieldWidth, int topRow, int bottomRow)
    {
        this.fieldWidth = fieldWidth;
        this.topRow = topRow;
        this.bottomRow = bottomRow;
        Respawn();
    }

    public int Left => (int)Math.Round(X);
    public int Row => (int)Math.Round(Y);

    public void Respawn()
    {
        X = (fieldWidth - Width) / 2.0;
        Y = bottomRow;
        PrevRow = Row;
        Alive = true;
        Invulnerable = RespawnShield;
        cooldown = 0;
    }

    public void Update(double dt)
    {
        if (!Alive) return;
        PrevRow = Row;

        if (Input.Left) X -= Speed * dt;
        if (Input.Right) X += Speed * dt;
        if (Input.Up) Y -= Speed * RowsPerColumn * dt;      // row 0 is at the top, so up means a smaller Y
        if (Input.Down) Y += Speed * RowsPerColumn * dt;

        // Slide the middle of the ship toward the finger, but no faster than TouchSpeed.
        double step = TouchSpeed * dt;
        if (Input.TargetX is double column)
            X += Math.Clamp(column - Width / 2.0 - X, -step, step);
        if (Input.TargetY is double row)
            Y += Math.Clamp(row - 0.5 - Y, -step * RowsPerColumn, step * RowsPerColumn);

        X = Math.Clamp(X, 0, fieldWidth - Width);
        Y = Math.Clamp(Y, topRow, bottomRow);

        cooldown = Math.Max(0, cooldown - dt);
        Invulnerable = Math.Max(0, Invulnerable - dt);
    }

    /// <summary>Returns true if the ship fires this frame.</summary>
    public bool TryFire(int bulletsOnScreen, int maxBullets)
    {
        if (!Alive || !Input.Fire || cooldown > 0 || bulletsOnScreen >= maxBullets) return false;
        cooldown = FireCooldown;
        return true;
    }

    public void Draw(Renderer r)
    {
        if (!Alive) return;
        // Blink while the respawn shield is up.
        if (Invulnerable > 0 && (int)(Invulnerable * 10) % 2 == 0) return;

        r.Text(Left, Row, "/A\\", ConsoleColor.DarkBlue);
        r.Put(Left + 1, Row, 'A', ConsoleColor.DarkRed);
    }
}
