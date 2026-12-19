namespace StarSwarm;

/// <summary>
/// The grid of enemies at the top of the screen. It sways side to side
/// and every so often sends an enemy diving at the player.
/// </summary>
public class Formation
{
    public const int Rows = 4, Cols = 8;
    const int WideSpacing = 6, NarrowSpacing = 4;   // columns between enemies; narrow is for phones
    const int SpacingY = 2;
    const double SwayAmount = 4, SwaySpeed = 0.8;

    public readonly List<Enemy> Enemies = new();

    readonly int fieldWidth, topRow;
    readonly int spacingX;
    double swayTime;
    double diveTimer;

    public Formation(int fieldWidth, int topRow)
    {
        this.fieldWidth = fieldWidth;
        this.topRow = topRow;

        // Use the wide spacing if the whole grid still fits while it sways left and right.
        double wideGrid = (Cols - 1) * WideSpacing + Enemy.Width + SwayAmount * 2;
        spacingX = wideGrid <= fieldWidth ? WideSpacing : NarrowSpacing;
    }

    /// <summary>Screen column of a slot right now (it moves as the formation sways).</summary>
    public double SlotX(int col)
    {
        double gridWidth = (Cols - 1) * spacingX + Enemy.Width;
        double left = (fieldWidth - gridWidth) / 2;
        return left + col * spacingX + SwayAmount * Math.Sin(swayTime * SwaySpeed);
    }

    public double SlotY(int row) => topRow + row * SpacingY;

    /// <summary>Creates a fresh wave. Enemies start off-screen and fly in to their slots.</summary>
    public void Spawn()
    {
        Enemies.Clear();
        swayTime = 0;
        diveTimer = 1.5;

        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                EnemyType type;
                if (row == 0)
                {
                    if (col < 2 || col > 5) continue;   // only 4 Commanders, in the middle
                    type = EnemyType.Commander;
                }
                else if (row == 1) type = EnemyType.Striker;
                else type = EnemyType.Drone;

                // Left half comes in from the left, right half from the right, staggered.
                double startX = SlotX(col) + (col < Cols / 2 ? -25 : 25);
                double startY = -2 - col * 1.2 - row * 0.6;
                Enemies.Add(new Enemy(type, row, col, startX, startY));
            }
        }
    }

    /// <summary>Sways the grid and decides when the next enemy dives.</summary>
    public void Update(double dt, int wave, bool allowDives, double playerX, int playerRow)
    {
        swayTime += dt;
        if (!allowDives) return;

        diveTimer -= dt;
        if (diveTimer > 0) return;

        // Time until the next dive: shorter on later waves and when few enemies are left.
        double interval = Math.Max(0.5, 2.2 - wave * 0.2);
        if (Enemies.Count <= 6) interval *= 0.5;
        diveTimer = interval * (0.6 + Random.Shared.NextDouble() * 0.8);

        int outOfFormation = Enemies.Count(e => e.State != EnemyState.InFormation);
        int maxDivers = Math.Min(2 + wave / 2, 7);
        if (outOfFormation >= maxDivers) return;

        var candidates = Enemies.Where(e => e.State == EnemyState.InFormation).ToList();
        if (candidates.Count == 0) return;

        var diver = candidates[Random.Shared.Next(candidates.Count)];
        double speed = Math.Min(9 + wave, 18);                      // rows per second
        int shots = 1 + Random.Shared.Next(Math.Min(1 + wave / 2, 3)); // 1 shot at first, more later
        double aimX = playerX + Random.Shared.Next(-4, 5);
        diver.StartDive(aimX, playerRow, speed, shots);
    }
}
