# Star Swarm: working rules

C# terminal space shooter (.NET 11). The user is a beginner: use plain words and small steps.

## Starting a session
- Read only the "Checkpoint" section of `PROJECT-NOTES.md`, then run `git status -sb`.
- Open other files only when the current task needs them, and read only the relevant part.
- Never read `bin/`, `obj/`, or `LEARN-CSHARP.md` (long) unless the task is about them.
- Keep command output short (`dotnet build -v q`, `| tail`).

## Checkpoint every 5 tasks
After about 5 finished tasks, or when a big task ends:
1. Rewrite the "Checkpoint" section of `PROJECT-NOTES.md`: what's done, decisions, next step. Replace old text instead of adding to it, and keep it under 30 lines.
2. Tell the user: "Checkpoint saved. Type `/clear`, then say: continue Star Swarm."

## Scope
- Do what was asked, then stop. Mention bigger ideas in one line.
- Ask before installing anything, pushing, or deploying.

# Compact instructions

Keep: the current task, decisions made, files changed, current branch, and the next step.
Drop: full file contents, build logs, search results, and finished discussions.
