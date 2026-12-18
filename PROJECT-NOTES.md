# Star Swarm: Project Notes

*Last updated: December 18, 2026*

## Checkpoint (Claude reads this first)
- **Now:** on `practice`. The game builds and runs. `CLAUDE.md` and this file are not committed yet.
- **Next step:** build the web version, when the user says go.
- **Web plan:** C# Blazor WebAssembly on the `web` branch, hosted on Vercel. Nothing to install. The user needs a free Vercel account.
- **Started already:** `git stash` "paused web version work" (made on `web`) has:
  - `Renderer` and `Input` split into shared files plus terminal-only `*.Console.cs` files
  - an empty Blazor project in `web/`
- **Still to do for web:**
  1. Switch to `web` and restore the stash.
  2. Split `Game.cs` the same way (the terminal loop goes in `Game.Console.cs`).
  3. Make `MyFirstApp.csproj` ignore `web/`, and link the shared game files into the web project.
  4. Draw the character grid on a canvas. Add keyboard, plus touch: drag to move, auto-fire while touching.
  5. Phones held upright get a narrower grid (about 40 columns), so enemy spacing must shrink to fit.
  6. Test in a browser, then deploy.
- **Not on `web`:** the goodbye screen and ship changes exist only on `practice`.
- **APK:** not started. Needs Godot .NET, its export templates and maybe Java 17. Do the web version first.

## What this project is
**Star Swarm** is a retro arcade space shooter that runs in the Windows terminal, written in C#.
It's my first C# project. I'm using it to learn C# with the lessons in `LEARN-CSHARP.md`.

- GitHub: https://github.com/galla-boragay/star-swarm (dev account)
- To play: open a terminal in this folder and type `dotnet run`
- Controls: ←/→ or A/D to move, Space to fire, P to pause, Q to quit, Enter to start

## Where everything is

| Branch | What's on it | On GitHub? |
|---|---|---|
| `main` | The finished game and the C# tutorial | ✅ Yes |
| `practice` | My learning playground: goodbye screen, respawn shield and ship colors | ❌ Only on my computer |
| `web` | Empty for now (same as `main`) | ❌ Only on my computer |

## What's done
- [x] Researched Galaga-style games and planned Star Swarm
- [x] Built the game: enemy formation, dive attacks, score, lives, waves
- [x] Put it on GitHub
- [x] Wrote the C# tutorial (`LEARN-CSHARP.md`)
- [x] Added a goodbye screen when quitting (on `practice`)
- [x] Wrote the resume entry (below)

## What's next
- [ ] Keep going with `LEARN-CSHARP.md`. I'm on **Lesson 1**.

## Ideas for later (paused, no rush)
- **Web version** you can play in a browser, hosted on Vercel. Some early work is saved in a git "stash" called *"paused web version work"*.
- **Android app (APK).** Not started.
- **README** for the GitHub page.

## Resume entry

**Star Swarm** — 2026
Developer | Personal Project | C#, .NET, Git/GitHub
- Built a retro arcade-style space shooter that runs in the Windows terminal, with an enemy formation, dive-attack enemy AI, scoring, lives and waves that get harder. I planned the features, built it with an AI coding assistant (Claude Code), then tested and customized it.
- About 1,080 lines of object-oriented C# across 10 classes, published on GitHub at github.com/galla-boragay/star-swarm

## Handy git commands
| Command | What it does |
|---|---|
| `git status` | Shows which branch I'm on and what changed |
| `git switch practice` / `git switch main` | Moves between branches |
| `git add .` then `git commit -m "message"` | Saves my changes |
| `git push` | Uploads to GitHub (only for `main` so far) |
| `git restore .` | ⚠️ Throws away changes I haven't saved yet |
