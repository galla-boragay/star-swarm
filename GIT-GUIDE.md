# Git guide for Star Swarm

How to save, publish and undo your work without help. Every git command you're told to use here was tried on a copy of this project first.

Most days you only need parts 1 and 2. Come back to parts 4 to 6 when something goes wrong.

> **Where to type:** open the project folder in VS Code, then **Terminal > New Terminal**. Type one line at a time and read what it answers.

---

## 1. How it fits together

```
your files ── git add ──▶ picked ── git commit ──▶ saved on this PC ── git push ──▶ GitHub ──▶ Vercel puts it online
```

| Word | Meaning |
|---|---|
| **commit** | A saved point in the project's history, with a short message |
| **branch** | A separate line of work. Changes on one don't touch the others |
| **merge** | Copy the commits from one branch into the branch you're on |
| **push** | Send your commits to GitHub |
| **pull** | Get commits from GitHub that your PC doesn't have yet |

Your three branches:

| Branch | Use it for |
|---|---|
| `practice` | The lessons and wild experiments. Nothing here can break the real game |
| `web` | Changes you want in the real game |
| `main` | The finished game. Pushing it updates the live site |

**Three rules that prevent most trouble**

1. Not sure what's going on? Type `git status`. It changes nothing, and it tells you your branch and what's unsaved.
2. Commit (or undo) your changes **before** you switch branches.
3. Run the game **before** you merge into `main`.

---

## 2. Change the real game and publish it

**Start on the right branch**
```
git switch web
```

**Make your change, then try both versions**
```
dotnet run
dotnet run --project web
```
The second one runs the browser version at http://localhost:5029. Press **Ctrl+C** in the terminal to stop it.

**Save it**
```
git status
git diff
git add .
git commit -m "Say what changed in a few words"
```
`git status` lists the changed files, and `git diff` shows the changed lines (press **q** to leave). If you see a file you didn't mean to change, undo it first (part 4).

**Publish it**
```
git switch main
git merge web
git push
git switch web
```

**Check that it worked**

1. Wait about 3 minutes. Vercel has to build the site first.
2. Close **every** tab that has the game open, then open https://star-swarm-dun.vercel.app again.
3. On your phone: open the app once with internet, close it fully, and open it again.

The game keeps a saved copy on your device so it can run offline. That's why the **first** time you open it after a push, you can still see the old version.

Still old after that? Log in to vercel.com, open the project and look at **Deployments**. *Ready* means it's online. *Error* means the build failed: click it and read the last lines of the log. When a build fails, the old version stays online, so your players don't notice.

---

## 3. Practice without fear

**Do this once, now.** Your `practice` branch is older than the real game, so bring it up to date:
```
git switch practice
git merge main
```

Then do your lessons there. After each experiment, pick one:

| You want to... | Type |
|---|---|
| Throw the experiment away | `git restore .` |
| Keep it | `git add .` then `git commit -m "Add triple shot"` |

**Made something good?** Move it into the real game:
```
git switch web
git merge practice
```
This brings over **everything** you committed on `practice`, so only commit the things you want to keep. Test it, then do "Publish it" from part 2.

**Back up your practice.** `practice` is only on your PC until you push it:
```
git push -u origin practice
```
After the first time, plain `git push` is enough while you're on `practice`. It doesn't change the live site.

---

## 4. Undo a mistake

Find your situation from top to bottom:

| What happened | Type | Good to know |
|---|---|---|
| I changed a file and want it back | `git restore Player.cs` | ⚠️ The change is gone for good |
| I want **all** files back | `git restore .` | ⚠️ Same. New files you made stay; delete them yourself |
| I typed `git add .` too early | `git restore --staged .` | Your changes are kept |
| Typo in my last commit message | `git commit --amend -m "Better message"` | Only if you haven't pushed it |
| I committed too early | `git reset --soft HEAD~1` | Only if you haven't pushed it. Your changes are kept |
| I pushed something that broke the game | see below | |

**Undo something you already pushed**
```
git switch main
git revert --no-edit HEAD
git push
git switch web
git merge main
```
`revert` doesn't erase anything. It adds a new commit that does the opposite of the last one.

**Look at an old version**
```
git log --oneline
git switch --detach f057f9b
git switch web
```
The first line lists your commits (press **q** to leave). The second opens one of them; use a code from your own list. The third brings you back.

**Get one file back from an old version**
```
git restore --source=f057f9b Player.cs
```

> **Don't use these on your own:** `git push --force`, `git reset --hard` and `git clean`. They can delete work that you can't get back. If a website tells you to type one, look for another way first.

---

## 5. What is git trying to tell me?

| You see | It means | Do this |
|---|---|---|
| `nothing to commit, working tree clean` | Everything is already saved | Nothing. All good |
| `no changes added to commit` | You forgot `git add` | `git add .` and commit again |
| `Your local changes ... would be overwritten by checkout` | You have unsaved changes | Commit them or `git restore .`, then switch |
| `webb - not something we can merge` | The branch name has a typo | Type it again. `git branch` lists the names |
| `[rejected] main -> main (fetch first)` | GitHub has commits your PC doesn't | `git pull --no-edit`, then `git push` |
| `has no upstream branch` | First push of this branch | `git push -u origin practice` |
| `CONFLICT ... Automatic merge failed` | Two branches changed the same lines | Part 6 |
| `HEAD detached at ...` | You're looking at an old version | `git switch web` |
| `not a git repository` | The terminal is in the wrong folder | Open the project folder in VS Code, then a new terminal |
| `Please tell me who you are` | This folder has no name and email set yet | The two `git config` lines from part 7 |
| `LF will be replaced by CRLF` | A note about line endings | Nothing. It's harmless |
| A list that ends with `:` or `(END)` | Git is showing a long text | Press **q** |
| A strange screen full of `~` signs | An editor called Vim opened | Press **Esc**, type `:wq`, press **Enter** |
| A GitHub sign-in window | GitHub wants to know it's you | Sign in with your dev account |

---

## 6. Fixing a conflict

A conflict isn't an error. Git found two different versions of the same lines and wants **you** to choose. The file looks like this:

```
<<<<<<< HEAD
    const int StartingLives = 9;
=======
    const int StartingLives = 5;
>>>>>>> web
```

The top part is from the branch you're on. The bottom part is from the branch you're merging in.

1. Open the file. VS Code shows buttons above it: **Accept Current Change** (top), **Accept Incoming Change** (bottom) or **Accept Both Changes**.
2. Check that no `<<<<<<<`, `=======` or `>>>>>>>` lines are left.
3. Run the game.
4. Save the result:
   ```
   git add .
   git commit --no-edit
   ```

**Want out?** `git merge --abort` puts everything back to how it was before the merge.

---

## 7. Practice drill (15 minutes)

Do this once in a throwaway folder, so your first conflict isn't in the real game.

1. Make the folder next to your project and open it:
   ```
   cd ..
   mkdir git-drill
   cd git-drill
   git init -b main
   git config user.name "Practice"
   git config user.email "practice@example.com"
   code .
   ```
   The two `git config` lines tell git who is saving. Your Star Swarm folder already has this, but every new folder needs it once.
2. In the new VS Code window, make a file `notes.txt` with one line: `My ship is blue`. Open a terminal there and save it:
   ```
   git add .
   git commit -m "Add notes"
   ```
3. Make a branch, change the line to `My ship is red`, and save the file. Then:
   ```
   git switch -c idea
   git commit -am "Red ship"
   ```
   (`-am` means "add and commit", for files git already knows.)
4. Go back with `git switch main`. The line is blue again! Change it to `My ship is green`, save the file, and:
   ```
   git commit -am "Green ship"
   git merge idea
   ```
5. You have a conflict. Fix it with part 6.
6. Type `git log --oneline --graph` and find your two branches coming together.
7. Done. Close that window and delete the `git-drill` folder.

---

## 8. Cheat sheet

| I want to... | Type |
|---|---|
| See where I am | `git status` |
| See what I changed | `git diff` |
| Save | `git add .` then `git commit -m "message"` |
| See my history | `git log --oneline` |
| Change branch | `git switch web` |
| Bring another branch in | `git merge practice` |
| Send to GitHub | `git push` |
| Throw away unsaved changes | `git restore .` |
| Cancel a merge | `git merge --abort` |

VS Code can do most of this with buttons too: press **Ctrl+Shift+G**.

Want to read more? The book *Pro Git* is free: https://git-scm.com/book
