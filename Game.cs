namespace StarSwarm;

public enum GameState { Title, Playing, Paused, GameOver, Goodbye }

/// <summary>
/// Owns everything in the game: the rules, the score and what gets drawn.
/// Each version runs the main loop (read input -> update the world -> draw a frame) its own way:
/// Game.Console.cs for the terminal, web/Game.Web.cs for the browser.
/// </summary>
public partial class Game
{
    const double Dt = 1.0 / 30.0;            // length of one update step, in seconds
    const int StartingLives = 3;
    const int ExtraLifeEvery = 10_000;       // points needed for each bonus ship
    const int MaxPlayerBullets = 2;
    const double PlayerBulletSpeed = -35;    // rows per second (negative = up)
    const double GoodbyeSeconds = 2.5;       // how long the goodbye screen stays up
    const int NarrowWidth = 60;              // below this many columns we use shorter texts (phones)

    readonly int width, height;
    readonly string goodbyeMessage;
    double goodbyeTimer;
    bool quitFromTitle;                      // the web version only closes when you quit on the title screen
    readonly Renderer renderer;
    readonly Starfield starfield;
    readonly Player player;
    readonly Formation formation;
    readonly List<Bullet> bullets = new();
    readonly List<Explosion> explosions = new();

    GameState state = GameState.Title;
    bool running = true;
    double accumulated;                      // real time that the game logic hasn't used up yet
    double time;                             // total seconds since the game started (for animations)

    int score, highScore, highScoreAtStart, lives, wave, nextExtraLife;
    double bannerTimer;                      // "WAVE N" message; enemies don't dive while it shows
    double respawnTimer, waveClearTimer, gameOverTimer;

    public Game(int width, int height, string goodbyeMessage)
    {
        this.width = width;
        this.height = height;
        this.goodbyeMessage = goodbyeMessage;
        renderer = new Renderer(width, height);
        starfield = new Starfield(width, height);

        int topRow = Input.TouchScreen ? 5 : 3;   // the highest row of enemies; leaves room for the touch buttons
        formation = new Formation(width, topRow);
        player = new Player(width, topRow, bottomRow: height - 2);
    }

    // ------------------------------------------------------------------ main loop

    /// <summary>
    /// Moves the game forward by the real time that passed since the last frame.
    /// The logic runs in fixed steps so it plays at the same speed on every computer.
    /// </summary>
    void Advance(double elapsed)
    {
        accumulated += Math.Min(elapsed, 0.25);   // don't try to catch up after a long stall
        while (accumulated >= Dt)
        {
            Update(Dt);
            Input.ClearPresses();
            accumulated -= Dt;
        }
    }

    // ------------------------------------------------------------------ updating

    void Update(double dt)
    {
        time += dt;

        // The goodbye screen: keep the stars moving, count down, then end the program.
        if (state == GameState.Goodbye)
        {
            starfield.Update(dt);
            goodbyeTimer -= dt;
            if (goodbyeTimer <= 0 || Input.Quit) running = false;   // pressing Q again skips the wait
            return;
        }

        // Q (or Ctrl+C) doesn't stop right away; it switches to the goodbye screen first.
        if (Input.Quit)
        {
            quitFromTitle = state == GameState.Title;
            state = GameState.Goodbye;
            goodbyeTimer = GoodbyeSeconds;
            return;
        }

        switch (state)
        {
            case GameState.Title:
            case GameState.GameOver:
                starfield.Update(dt);
                if (Input.Start) StartGame();
                break;

            case GameState.Paused:
                if (Input.Pause || Input.Start) state = GameState.Playing;
                break;

            case GameState.Playing:
                if (Input.Pause)
                {
                    state = GameState.Paused;
                    break;
                }
                starfield.Update(dt);
                UpdatePlaying(dt);
                break;
        }
    }

    void StartGame()
    {
        score = 0;
        lives = StartingLives;
        wave = 0;
        nextExtraLife = ExtraLifeEvery;
        highScoreAtStart = highScore;
        explosions.Clear();
        player.Respawn();
        state = GameState.Playing;
        NextWave();
    }

    void NextWave()
    {
        wave++;
        bullets.Clear();
        formation.Spawn();
        bannerTimer = 2.5;
        waveClearTimer = 0;
    }

    void UpdatePlaying(double dt)
    {
        bannerTimer = Math.Max(0, bannerTimer - dt);

        // --- Player
        if (player.Alive)
        {
            player.Update(dt);
            int playerShots = bullets.Count(b => b.FromPlayer);
            if (player.TryFire(playerShots, MaxPlayerBullets))
                bullets.Add(new Bullet(player.Left + 1, player.Row - 1, PlayerBulletSpeed, fromPlayer: true));
        }
        else if (lives > 0)
        {
            respawnTimer -= dt;
            if (respawnTimer <= 0)
            {
                player.Respawn();
                bullets.RemoveAll(b => !b.FromPlayer);   // give the player a fair restart
            }
        }

        // --- Enemies
        bool allowDives = bannerTimer <= 0 && player.Alive;
        formation.Update(dt, wave, allowDives, player.X, player.Row);

        double enemyBulletSpeed = Math.Min(16 + wave, 26);
        foreach (var enemy in formation.Enemies)
        {
            bool fires = enemy.Update(dt, formation.SlotX(enemy.Col), formation.SlotY(enemy.Row),
                                      width, height, player.Row);
            if (fires)
                bullets.Add(new Bullet(enemy.Left + 1, enemy.ScreenRow + 1, enemyBulletSpeed, fromPlayer: false));
        }

        // --- Bullets
        foreach (var bullet in bullets)
        {
            bullet.Update(dt);
            if (bullet.Y < 1 || bullet.Y >= height) bullet.Alive = false;
        }

        CheckCollisions();

        bullets.RemoveAll(b => !b.Alive);
        formation.Enemies.RemoveAll(e => !e.Alive);

        foreach (var explosion in explosions) explosion.Update(dt);
        explosions.RemoveAll(e => e.Done);

        // --- Wave cleared?
        if (formation.Enemies.Count == 0 && lives > 0)
        {
            waveClearTimer += dt;
            if (waveClearTimer >= 1.5) NextWave();
        }

        // --- Out of lives?
        if (lives <= 0)
        {
            gameOverTimer -= dt;
            if (gameOverTimer <= 0) state = GameState.GameOver;
        }
    }

    void CheckCollisions()
    {
        // Player shots vs enemies
        foreach (var bullet in bullets.Where(b => b.FromPlayer && b.Alive))
        {
            foreach (var enemy in formation.Enemies.Where(e => e.Alive))
            {
                if (bullet.Hits(enemy.Left, Enemy.Width, enemy.ScreenRow))
                {
                    bullet.Alive = false;
                    DestroyEnemy(enemy);
                    break;
                }
            }
        }

        if (!player.Alive || player.Invulnerable > 0) return;

        // Enemy shots vs player
        foreach (var bullet in bullets.Where(b => !b.FromPlayer && b.Alive))
        {
            if (bullet.Hits(player.Left, Player.Width, player.Row))
            {
                bullet.Alive = false;
                KillPlayer();
                return;
            }
        }

        // Enemies crashing into the player. Not during "GET READY": then a new wave is still flying in.
        if (bannerTimer > 0) return;
        foreach (var enemy in formation.Enemies.Where(e => e.Alive))
        {
            if (Touches(enemy))
            {
                DestroyEnemy(enemy);
                KillPlayer();
                return;
            }
        }
    }

    /// <summary>Is this enemy touching the player's ship?</summary>
    bool Touches(Enemy enemy)
    {
        bool overlaps = enemy.Left < player.Left + Player.Width && player.Left < enemy.Left + Enemy.Width;

        // When they fly toward each other they can swap rows in one step and never be on the same row.
        // So we also check if the enemy was above the ship and is now below it (or the other way around).
        int rowsBefore = enemy.PrevRow - player.PrevRow;
        int rowsNow = enemy.ScreenRow - player.Row;
        bool swapped = (rowsBefore < 0 && rowsNow > 0) || (rowsBefore > 0 && rowsNow < 0);

        return overlaps && (rowsNow == 0 || swapped);
    }

    void DestroyEnemy(Enemy enemy)
    {
        enemy.Alive = false;
        explosions.Add(new Explosion(enemy.Left, enemy.ScreenRow));
        AddScore(enemy.Points);
    }

    void KillPlayer()
    {
        player.Alive = false;
        lives--;
        explosions.Add(new Explosion(player.Left, player.Row, big: true));
        respawnTimer = 1.5;
        if (lives <= 0) gameOverTimer = 2.0;
    }

    void AddScore(int points)
    {
        score += points;
        highScore = Math.Max(highScore, score);
        while (score >= nextExtraLife)
        {
            lives++;
            nextExtraLife += ExtraLifeEvery;
        }
    }

    // ------------------------------------------------------------------ drawing

    /// <summary>Draws one frame onto the renderer's grid (showing the grid is up to each version).</summary>
    void Draw()
    {
        renderer.Clear();
        starfield.Draw(renderer);

        if (state == GameState.Title)
        {
            DrawTitle();
        }
        else if (state == GameState.Goodbye)
        {
            DrawGoodbye();   // only the stars (drawn above) plus the message: no score, enemies or ship
        }
        else
        {
            DrawPlayfield();
            DrawHud();
            if (state == GameState.Paused) DrawPaused();
            if (state == GameState.GameOver) DrawGameOver();
        }
        DrawButtons();   // only on touch screens (see Game.Touch.cs)
    }

    void DrawPlayfield()
    {
        foreach (var enemy in formation.Enemies) enemy.Draw(renderer, time);

        foreach (var bullet in bullets)
        {
            if (bullet.FromPlayer) renderer.Put(bullet.X, bullet.Row, '|', ConsoleColor.White);
            else renderer.Put(bullet.X, bullet.Row, '!', ConsoleColor.Red);
        }

        player.Draw(renderer);
        foreach (var explosion in explosions) explosion.Draw(renderer);

        if (bannerTimer > 0 && state == GameState.Playing)
        {
            renderer.TextCentered(height / 2, $"W A V E   {wave}", ConsoleColor.Cyan);
            renderer.TextCentered(height / 2 + 2, "GET READY", ConsoleColor.White);
        }
    }

    /// <summary>Empty columns between the text and the sides of the screen.</summary>
    int Margin => width < NarrowWidth ? 1 : 2;

    void DrawHud()
    {
        bool narrow = width < NarrowWidth;
        int maxShips = narrow ? 5 : 6;    // on phones, keeps the lives from bumping into the high score
        const int row = 1;                // one row down from the top edge

        renderer.Text(Margin, row, $"SCORE {score:D6}", ConsoleColor.White);
        renderer.TextCentered(row, $"HI {highScore:D6}", ConsoleColor.Red);

        // The wave number stays in the corner and the ships end just before it,
        // so losing a ship doesn't move anything else.
        string waveText = narrow ? $"W{wave}" : $"WAVE {wave}";
        string ships = string.Concat(Enumerable.Repeat("A ", Math.Clamp(lives, 0, maxShips))) + " ";
        int waveColumn = width - Margin - waveText.Length;
        renderer.Text(waveColumn, row, waveText, ConsoleColor.Cyan);
        renderer.Text(waveColumn - ships.Length, row, ships, ConsoleColor.Green);
    }

    void DrawTitle()
    {
        int y = (height - 21) / 2;   // the title screen is 21 rows tall: put it in the middle
        renderer.TextCentered(y, "*   S T A R   S W A R M   *", ConsoleColor.Yellow);
        renderer.TextCentered(y + 2, Tagline, ConsoleColor.DarkGray);

        int x = (width - 27) / 2;
        DrawLegendLine(x, y + 5, new Enemy(EnemyType.Commander, 0, 0, 0, 0), "COMMANDER", 150);
        DrawLegendLine(x, y + 6, new Enemy(EnemyType.Striker, 0, 0, 0, 0), "STRIKER", 80);
        DrawLegendLine(x, y + 7, new Enemy(EnemyType.Drone, 0, 0, 0, 0), "DRONE", 50);
        renderer.TextCentered(y + 9, width < NarrowWidth
            ? "Hit diving enemies for DOUBLE points!"
            : "Hit enemies while they dive for DOUBLE points!", ConsoleColor.Gray);

        if (Input.TouchScreen)
        {
            renderer.TextCentered(y + 12, "DRAG ................ move ", ConsoleColor.Gray);
            renderer.TextCentered(y + 13, "HOLD ................ fire ", ConsoleColor.Gray);
            renderer.TextCentered(y + 14, $"{PauseButton} ........... pause", ConsoleColor.Gray);
            renderer.TextCentered(y + 15, $"{QuitButton} ............ quit ", ConsoleColor.Gray);
        }
        else
        {
            renderer.TextCentered(y + 12, "ARROWS or WASD ...... move ", ConsoleColor.Gray);
            renderer.TextCentered(y + 13, "SPACE ............... fire ", ConsoleColor.Gray);
            renderer.TextCentered(y + 14, "P ................... pause", ConsoleColor.Gray);
            renderer.TextCentered(y + 15, "Q ................... quit ", ConsoleColor.Gray);
        }

        if ((int)(time * 2) % 2 == 0)
            renderer.TextCentered(y + 18, Input.TouchScreen ? "TAP TO START" : "PRESS ENTER TO START", ConsoleColor.White);
        renderer.TextCentered(y + 20, $"HIGH SCORE {highScore:D6}", ConsoleColor.Red);
    }

    void DrawLegendLine(int x, int y, Enemy sample, string name, int points)
    {
        renderer.Text(x, y, sample.Glyph(time), sample.Color);
        renderer.Text(x + 5, y, name.PadRight(12, ' ') + $"{points,3} PTS", ConsoleColor.Gray);
    }

    void DrawGoodbye()
    {
        renderer.TextCentered(height / 2, goodbyeMessage, ConsoleColor.Yellow);
    }

    void DrawPaused()
    {
        renderer.TextCentered(height / 2, "  P A U S E D  ", ConsoleColor.White);
        renderer.TextCentered(height / 2 + 2, Input.TouchScreen ? "  tap to continue  " : "  press P to continue  ", ConsoleColor.Gray);
    }

    void DrawGameOver()
    {
        int y = height / 2 - 3;
        renderer.TextCentered(y, "  G A M E   O V E R  ", ConsoleColor.Red);
        renderer.TextCentered(y + 2, $"  SCORE {score:D6}  ", ConsoleColor.White);
        if (score > highScoreAtStart)
            renderer.TextCentered(y + 3, "  NEW HIGH SCORE!  ", ConsoleColor.Yellow);
        renderer.TextCentered(y + 6, Input.TouchScreen ? "  TAP = play again  " : "  ENTER = play again    Q = quit  ", ConsoleColor.Gray);
    }
}
