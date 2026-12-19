namespace StarSwarm;

public enum EnemyType { Drone, Striker, Commander }

public enum EnemyState
{
    InFormation,   // sitting in its slot at the top
    Diving,        // swooping down at the player
    Returning,     // flying back to its slot (also used for the fly-in at the start of a wave)
}

/// <summary>One alien. Its behavior is a small "state machine" driven by EnemyState.</summary>
public class Enemy
{
    public const int Width = 3;
    const double ReturnSpeed = 18;      // columns per second when flying back to its slot
    const double MinDiveRows = 6;       // a dive takes at least this many rows to reach its target

    public readonly EnemyType Type;
    public readonly int Row, Col;       // its slot in the formation
    public double X, Y;
    public int PrevRow;                 // the row it was on one step ago
    public EnemyState State = EnemyState.Returning;
    public bool Alive = true;

    // Dive settings, chosen when a dive starts.
    double diveStartX, diveStartY, diveTargetX, diveTargetY;
    double diveSpeed, wobbleSize, wobbleSpeed, diveTime;
    int shotsLeft;
    double shotTimer;

    public Enemy(EnemyType type, int row, int col, double startX, double startY)
    {
        Type = type;
        Row = row;
        Col = col;
        X = startX;
        Y = startY;
        PrevRow = ScreenRow;
    }

    public int Left => (int)Math.Round(X);
    public int ScreenRow => (int)Math.Round(Y);

    int BasePoints => Type switch
    {
        EnemyType.Commander => 150,
        EnemyType.Striker => 80,
        _ => 50,
    };

    /// <summary>Enemies are worth double if you hit them while they're out of formation.</summary>
    public int Points => State == EnemyState.InFormation ? BasePoints : BasePoints * 2;

    public ConsoleColor Color => Type switch
    {
        EnemyType.Commander => ConsoleColor.Yellow,
        EnemyType.Striker => ConsoleColor.Magenta,
        _ => ConsoleColor.Cyan,
    };

    /// <summary>Each enemy has two animation frames that alternate a few times per second.</summary>
    public string Glyph(double time)
    {
        bool alt = (int)(time * 3) % 2 == 1;
        return Type switch
        {
            EnemyType.Commander => alt ? ">M<" : "<M>",
            EnemyType.Striker => alt ? "}W{" : "{W}",
            _ => alt ? "(O)" : "(o)",
        };
    }

    public void StartDive(double targetX, int targetRow, double speed, int shots)
    {
        var rng = Random.Shared;
        State = EnemyState.Diving;
        diveStartX = X;
        diveStartY = Y;
        diveTargetX = targetX;
        // The ship can be right next to this enemy, or even above it. Then the dive still takes
        // a few rows to get to the target column, so the enemy never jumps sideways.
        double rowsNeeded = Math.Max(MinDiveRows, Math.Abs(targetX - X) / 4);
        diveTargetY = Math.Max(targetRow, Y + rowsNeeded);
        diveSpeed = speed;
        wobbleSize = (3 + rng.NextDouble() * 5) * (rng.Next(2) == 0 ? -1 : 1);
        wobbleSpeed = 2 + rng.NextDouble() * 2;
        diveTime = 0;
        shotsLeft = shots;
        shotTimer = 0.4 + rng.NextDouble() * 0.6;
    }

    /// <summary>Moves the enemy. Returns true if it wants to fire a shot this frame.</summary>
    public bool Update(double dt, double slotX, double slotY, int fieldWidth, int fieldHeight, int playerRow)
    {
        PrevRow = ScreenRow;
        switch (State)
        {
            case EnemyState.InFormation:
                X = slotX;
                Y = slotY;
                return false;

            case EnemyState.Diving:
                diveTime += dt;
                Y += diveSpeed * dt;

                // Drift from the start column toward the target column as it falls,
                // plus a side-to-side wobble so the path curves.
                double progress = Math.Clamp((Y - diveStartY) / (diveTargetY - diveStartY), 0, 1);
                X = diveStartX + (diveTargetX - diveStartX) * progress
                    + wobbleSize * Math.Sin(diveTime * wobbleSpeed);
                X = Math.Clamp(X, 0, fieldWidth - Width);

                // Fell off the bottom: reappear above the top and fly home.
                if (Y > fieldHeight)
                {
                    Y = -1;
                    PrevRow = ScreenRow;   // it jumped, so it didn't fly past anything on the way
                    State = EnemyState.Returning;
                    return false;
                }

                shotTimer -= dt;
                if (shotsLeft > 0 && shotTimer <= 0 && Y < playerRow - 4)
                {
                    shotsLeft--;
                    shotTimer = 0.35 + Random.Shared.NextDouble() * 0.5;
                    return true;
                }
                return false;

            case EnemyState.Returning:
                X = MoveToward(X, slotX, ReturnSpeed * dt);
                Y = MoveToward(Y, slotY, ReturnSpeed * 0.6 * dt);
                if (X == slotX && Y == slotY) State = EnemyState.InFormation;
                return false;
        }
        return false;
    }

    static double MoveToward(double value, double target, double maxStep)
    {
        if (Math.Abs(target - value) <= maxStep) return target;
        return value + Math.Sign(target - value) * maxStep;
    }

    public void Draw(Renderer r, double time)
    {
        if (ScreenRow < 1) return;   // row 0 is the score bar
        r.Text(Left, ScreenRow, Glyph(time), Color);
    }
}
