namespace StarSwarm;

/// <summary>Background stars drifting down the screen to give a feeling of flying through space.</summary>
public class Starfield
{
    class Star
    {
        public int X;
        public double Y;
        public double Speed;
    }

    readonly Star[] stars;
    readonly int width, height;

    public Starfield(int width, int height, int count = 35)
    {
        this.width = width;
        this.height = height;
        stars = new Star[count];
        for (int i = 0; i < count; i++)
        {
            stars[i] = new Star
            {
                X = Random.Shared.Next(width),
                Y = 1 + Random.Shared.NextDouble() * (height - 1),
                Speed = 1.5 + Random.Shared.NextDouble() * 4.5,
            };
        }
    }

    public void Update(double dt)
    {
        foreach (var star in stars)
        {
            star.Y += star.Speed * dt;
            if (star.Y >= height)
            {
                star.Y = 1;
                star.X = Random.Shared.Next(width);
            }
        }
    }

    public void Draw(Renderer r)
    {
        foreach (var star in stars)
        {
            // Faster stars look closer, so draw them brighter.
            var color = star.Speed > 4 ? ConsoleColor.Gray : ConsoleColor.DarkGray;
            r.Put(star.X, (int)star.Y, '.', color);
        }
    }
}
