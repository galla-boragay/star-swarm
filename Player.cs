namespace StarSwarm;

/// <summary>The player's ship: moves left/right along the bottom and fires upward.</summary>
public class Player
{
    public const int Width = 3;
    const double Speed = 30;            // columns per second
    const double TouchSpeed = 60;       // columns per second when chasing a finger
    const double FireCooldown = 0.22;   // seconds between shots
    const double RespawnShield = 4.0;   // seconds of invulnerability after respawning

    public double X;
    public readonly int Y;
    public bool Alive = true;
    public double Invulnerable;         // seconds of shield left

    readonly int fieldWidth;
    double cooldown;

    public Player(int fieldWidth, int y)
    {
        this.fieldWidth = fieldWidth;
        Y = y;
        Respawn();
    }

    public int Left => (int)Math.Round(X);

    public void Respawn()
    {
        X = (fieldWidth - Width) / 2.0;
        Alive = true;
        Invulnerable = RespawnShield;
        cooldown = 0;
    }

    public void Update(double dt)
    {
        if (!Alive) return;

        if (Input.Left) X -= Speed * dt;
        if (Input.Right) X += Speed * dt;
        if (Input.TargetX is double finger)
        {
            // Slide the middle of the ship toward the finger, but no faster than TouchSpeed.
            double distance = finger - Width / 2.0 - X;
            X += Math.Clamp(distance, -TouchSpeed * dt, TouchSpeed * dt);
        }
        X = Math.Clamp(X, 0, fieldWidth - Width);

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

        r.Text(Left, Y, "/A\\", ConsoleColor.DarkBlue);
        r.Put(Left + 1, Y, 'A', ConsoleColor.DarkRed);
    }
}
