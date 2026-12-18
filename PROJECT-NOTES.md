# Star Swarm: Project Notes

*Last updated: December 18, 2026*

## Checkpoint (Claude reads this first)
- **Now:** on `web`. The web version works on this computer and is tested. It is **not committed yet** and not online.
- **Next step:** commit on `web`, then put it on Vercel. Ask the user first. In Vercel: Add New > Project > import `star-swarm`.
- **Play it:** terminal: `dotnet run`. Web: `dotnet run --project web`, then open http://localhost:5029
- **How the code is split:**
  - Shared game files stay in the main folder. The web project links to them, so one change updates both versions.
  - Terminal-only: `Program.cs` and `*.Console.cs`. Browser-only: `web/*.Web.cs`, `web/Pages/Home.razor`, `web/wwwroot/js/starswarm.js`.
- **Decisions:**
  - Screen is 120x26 characters, or 40x36 on phones held upright (enemies stand closer together).
  - Touch: drag to move, fires while touching, tap to start. Switching tabs or apps pauses the game.
  - On the web, quitting shows the goodbye screen and then goes back to the title.
  - The high score resets when the page is reloaded.
- **Tested:** hidden desktop and phone-sized browsers, on the release build. Not tried on a real phone yet.
- **For Vercel:** `vercel.json` runs `web/vercel-build.sh`, which downloads .NET and makes the site in `dist/wwwroot` (about 3 MB to download). Vercel puts the `main` branch online, so `main` must contain the web version first. The Vercel account is ready and linked to GitHub.
- **Branches:** `web` has everything from `practice`. `git stash` "paused web version work" is now only a backup; delete it after the web commit, if the user agrees.
- **APK:** not started. Needs Godot .NET, its export templates and maybe Java 17.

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
| `web` | Everything from `practice`, plus the browser version | ❌ Only on my computer |

## What's done
- [x] Researched Galaga-style games and planned Star Swarm
- [x] Built the game: enemy formation, dive attacks, score, lives, waves
- [x] Put it on GitHub
- [x] Wrote the C# tutorial (`LEARN-CSHARP.md`)
- [x] Added a goodbye screen when quitting (on `practice`)
- [x] Wrote the resume entry (below)
- [x] Built the web version, for computers and phones (on `web`, not online yet)

## What's next
- [ ] Keep going with `LEARN-CSHARP.md`. I'm on **Lesson 1**.

## Ideas for later (paused, no rush)
- **Put the web version online** with Vercel. It already works on my computer.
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
