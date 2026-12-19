# Star Swarm: Project Notes

*Last updated: December 19, 2026*

## Checkpoint (Claude reads this first)
- **Now:** the game is online at https://star-swarm-dun.vercel.app and installed on the user's Android phone. Moving up and down and quitting from the main menu are pushed, and tested on the live site.
- **Pause:** the user's paid Claude plan ends around 2026-12-22, for about a month. Meanwhile they learn alone with `LEARN-CSHARP.md` (month plan, fixed and tested tasks, projects A to F) and `GIT-GUIDE.md`, on the `practice` branch.
- **Next step, when the user is back:** run `git log --oneline --all -15` to see what they made alone, and ask how the lessons went. Ask if `[ QUIT ]` on the main menu closes the app on their phone (it couldn't be tested here). Then the real APK in C#, with its own plan.
- **Git:** the user is learning git and runs commit, merge and push themselves. Give them the commands. Vercel puts `main` online after each push.
- **Play it:** terminal: `dotnet run`. Web: `dotnet run --project web`, then open http://localhost:5029
- **How the code is split:**
  - Shared game files stay in the main folder. The web project links to them, so one change updates both versions.
  - Terminal-only: `Program.cs` and `*.Console.cs`. Browser-only: `web/*.Web.cs`, `web/Pages/Home.razor`, `web/wwwroot/js/starswarm.js`.
- **Decisions:**
  - Sizes: terminal 100x30 (set in `Program.cs`). The web version picks its grid from the screen size (`GridFor` in `Home.razor`): at least 40x26, or 40x28 on touch screens. It only changes size on the title screen or at "play again", never during a game.
  - Top text stays 2 columns from the sides (1 on phones) and 1 row from the top. Stars still show there. The wave number stays in the right corner, ships to its left (at most 5 on phones).
  - The ship flies from the bottom up to the top row of aliens (the user chose almost the whole screen). Touching any alien costs a life, except while "GET READY" shows, because a new wave is flying in then.
  - Touch: drag to move (the ship floats 3 rows above the finger), fires while touching, tap to start, `[ PAUSE ]` and `[ QUIT ]` buttons at the top (`Game.Touch.cs`). Switching tabs or apps pauses the game.
  - On the web, quitting on the title screen says goodbye and closes the page. If the browser refuses (a tab with other pages in its history), an end screen stays up. Quitting in a game goes back to the title. The high score resets on reload.
- **Versions, all in this one repo:** 1. installable web page (built), 2. real APK in C# (`android/`), 3. Godot APK (`godot/`). 2 and 3 each get their own plan later. `.apk` files go on GitHub Releases, not in commits. Ask before `dotnet workload install android`.
- **Logo:** `logo/star-swarm.png` is the original (the user made it with an AI). The icons in `web/wwwroot/icons/` are made from it. If an icon changes, give it a new file name, or browsers keep showing the old one.
- **Offline play:** `web/wwwroot/service-worker.published.js` saves the game on the device (`service-worker.js` does nothing, for developing). App name and icons: `manifest.webmanifest`. Keep the `\` in the `ServiceWorker` line of `StarSwarm.Web.csproj`; with `/` the offline part silently stops working. Players get a new version after fully closing and reopening the game.
- **Vercel:** `vercel.json` runs `web/vercel-build.sh`, which downloads .NET and makes the site in `dist/wwwroot`.
- **Backup:** `git stash` "paused web version work" is no longer needed. Delete it only if the user agrees.

## What this project is
**Star Swarm** is a retro arcade space shooter that runs in the Windows terminal, written in C#.
It's my first C# project. I'm using it to learn C# with the lessons in `LEARN-CSHARP.md`.

- GitHub: https://github.com/galla-boragay/star-swarm (dev account)
- To play: open a terminal in this folder and type `dotnet run`
- Controls: arrow keys or W/A/S/D to move, Space to fire, P to pause, Q to quit, Enter to start

## Where everything is

| Branch | What's on it | On GitHub? |
|---|---|---|
| `main` | The finished game (terminal and web) and the guides. Pushing it updates the live site | ✅ Yes |
| `web` | Changes for the real game, before they go to `main` | ❌ Only on my computer |
| `practice` | My playground for the lessons. Run `git merge main` there first, it's older | ❌ Only on my computer |

## What's done
- [x] Researched Galaga-style games and planned Star Swarm
- [x] Built the game: enemy formation, dive attacks, score, lives, waves
- [x] Put it on GitHub
- [x] Wrote the C# tutorial (`LEARN-CSHARP.md`)
- [x] Added a goodbye screen when quitting
- [x] Wrote the resume entry (below)
- [x] Built the web version, for computers and phones, and put it online
- [x] Made it installable and playable offline, with its own logo
- [x] Added moving up and down, and a real quit from the main menu
- [x] Wrote the git guide (`GIT-GUIDE.md`) and a plan for learning alone

## What's next
- [ ] Keep going with `LEARN-CSHARP.md`. I'm on **Lesson 1**. The month plan is at the top of that file.

## Ideas for later (paused, no rush)
- **Android app (APK).** Not started.
- **README** for the GitHub page.

## Resume entry

**Star Swarm** — 2026
Developer | Personal Project | C#, .NET, Git/GitHub
- Built a retro arcade-style space shooter that runs in the Windows terminal, with an enemy formation, dive-attack enemy AI, scoring, lives and waves that get harder. I planned the features, built it with an AI coding assistant (Claude Code), then tested and customized it.
- About 1,080 lines of object-oriented C# across 10 classes, published on GitHub at github.com/galla-boragay/star-swarm

## Handy git commands
The full guide is [GIT-GUIDE.md](GIT-GUIDE.md).

| Command | What it does |
|---|---|
| `git status` | Shows which branch I'm on and what changed |
| `git switch practice` / `git switch main` | Moves between branches |
| `git add .` then `git commit -m "message"` | Saves my changes |
| `git push` | Uploads to GitHub (only for `main` so far) |
| `git restore .` | ⚠️ Throws away changes I haven't saved yet |
