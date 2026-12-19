# Learn C# with Star Swarm

A step-by-step course that teaches C# basics by taking apart the Star Swarm game, one file at a time.
Each lesson is about 30–60 minutes. Do them in order. Each one builds on the one before.

> **Tip:** Open this file in VS Code with **Ctrl+Shift+V** (Markdown preview). You can then click file links like [Player.cs](Player.cs#L42) to jump straight to the code.

---

## The roadmap

| # | Lesson | File | C# you'll learn |
|---|---|---|---|
| 0 | [Get ready](#lesson-0--get-ready) | none | How to study code safely with git |
| 1 | [Where it all starts](#lesson-1--where-it-all-starts) | `Program.cs` | Statements, `const`, `if`, `try/finally` |
| 2 | [Variables and types](#lesson-2--variables-and-types) | `Player.cs` | `int`, `double`, `bool`, `string`, `char`, `Math` |
| 3 | [Classes and objects](#lesson-3--classes-and-objects) | `Bullet.cs` | `class`, `new`, constructors, fields, properties |
| 4 | [Methods and decisions](#lesson-4--methods-and-decisions) | `Player.cs`, `Bullet.cs` | Methods, parameters, `return`, `&&` `\|\|` `!` |
| 5 | [Enums and switch](#lesson-5--enums-and-switch) | `Enemy.cs` | `enum`, `switch`, `? :`, state machines |
| 6 | [Static and the keyboard](#lesson-6--static-and-the-keyboard) | `Input.cs` | `static`, `while` loops |
| 7 | [Arrays and loops](#lesson-7--arrays-and-loops) | `Starfield.cs`, `Renderer.cs` | Arrays, 2D arrays, `for`, `foreach`, `try/catch` |
| 8 | [Lists and LINQ](#lesson-8--lists-and-linq) | `Formation.cs` | `List<T>`, lambdas, `Where`, `Count` |
| 9 | [The game loop](#lesson-9--the-game-loop) | `Game.cs` | How every game runs, and why `dt` matters |
| 10 | [Following one bullet](#lesson-10--following-one-bullet) | `Game.cs` | How all the classes work together |
| 11 | [Text and formatting](#lesson-11--text-and-formatting) | `Game.cs` | String interpolation and format codes |
| 12 | [Capstone projects](#lesson-12--capstone-projects) | your choice | Build your own features |
| 13 | [One game, two versions](#lesson-13--one-game-two-versions) | `web/` | `partial`, nullable types, sharing code |

**How to study each lesson** (the same 5 steps every time):

1. **Read** the code the lesson points to.
2. **Predict** what will happen before you change anything.
3. **Change** it (each lesson has "Try it" tasks).
4. **Run** it with `dotnet run` and see if your prediction was right.
5. **Check yourself** with the questions at the end. Answers are hidden under ▶ arrows.

> **Line numbers move.** The links jump to a line number. After you change a file they can be a few lines off. Then press **Ctrl+F** and search for the name instead.

---

## Learning on your own

You don't need an AI to finish this course. Every "Check yourself" question has its answer under the ▶ arrow, and almost every project has a solution.

### A plan for one month

About 3 sessions a week, 30–60 minutes each. Falling behind is fine; just continue where you stopped. Put an `x` between the brackets when you finish something: `[x]`.

**Week 1: first steps**
- [ ] Lesson 0, and the "Practice drill" in [GIT-GUIDE.md](GIT-GUIDE.md)
- [ ] Lesson 1
- [ ] Lesson 2

**Week 2: the building blocks**
- [ ] Lesson 3 (the most important one, so take your time)
- [ ] Lesson 4
- [ ] Lesson 5

**Week 3: many things at once**
- [ ] Lesson 6
- [ ] Lesson 7
- [ ] Lesson 8

**Week 4: the whole game**
- [ ] Lesson 9
- [ ] Lesson 10
- [ ] Lesson 11

**After that, in any order**
- [ ] Project A (triple shot)
- [ ] Project E (a fence for the ship)
- [ ] Project B (save the high score)
- [ ] Project C (tough Commanders)
- [ ] Lesson 13 (how the web version works)
- [ ] Project F (power-ups)
- [ ] Project D (your own enemy)

### One session

1. **5 minutes:** say out loud what the last lesson was about, without looking.
2. **30 minutes:** do the lesson with the 5 steps above.
3. **10 minutes:** change something the lesson *didn't* ask for. This is where you learn the most.
4. **Last:** `git restore .` to throw the experiment away, or commit it to keep it.
5. **Finished the lesson?** *Now* put the `x` in the plan and save it: `git commit -am "Finish lesson 1"`. Do this after step 4, because `git restore .` erases an `x` you haven't committed.

### When you're stuck

**1. Read the first error.** One mistake can cause ten errors, so fix the first one and run again. This is how to read it:

```
Player.cs(70,32): error CS1002: ; expected
   file  line,column    code    what's wrong
```

**2. Look it up here.** These are the ones you'll meet most:

| Error | It means | Usual fix |
|---|---|---|
| `CS1002: ; expected` | A `;` is missing | Add it at the end of that line |
| `CS1513: } expected` | A `}` is missing | Count your braces. The real spot is often higher up |
| `CS0103: The name ... does not exist` | C# doesn't know this name | Check for a typo or a wrong capital letter |
| `CS1061: ... does not contain a definition for ...` | That object has no such field or method | Check the spelling, or add it to the class |
| `CS0266: Cannot implicitly convert type 'double' to 'int'` | You put a decimal in a whole-number box | Cast it: `(int)Math.Round(value)` |
| `CS0029: Cannot implicitly convert type ...` | Wrong type, like `"3"` instead of `3` | Use the right kind of value |
| `CS0191: A readonly field cannot be assigned to` | You're changing something that's fixed | Remove `readonly`, if it really should change |
| `... being used by another process` | The game is still running somewhere | Quit it in the other terminal, then try again |

**3. See what you changed.** `git diff` shows every line. Is there one you didn't mean to touch?

**4. Undo half.** Put half of your changes back and run it again. Now you know which half has the problem.

**5. Start over.** `git restore .` and try again. The second time always goes faster.

**6. Ask.** Search the web for the error code, or use any free AI chat. Paste the error plus the 10 or so lines around it, and write: *"I'm a C# beginner. Explain what's wrong and give me a hint, but not the full answer."*

**Free places to read more**
- [A tour of C#](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/): short lessons from Microsoft
- [C# documentation](https://learn.microsoft.com/dotnet/csharp/): look up any C# word
- [Compiler messages](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/): what the `CS` codes mean

---

## Lesson 0 – Get ready

**Use your practice branch** so you can experiment without breaking the real game. You already have one, but it's older than the game. Bring it up to date (do this once):

```
git switch practice
git merge main
```

Two git commands you'll use a lot:

| Command | What it does |
|---|---|
| `git restore .` | **Undo all your unsaved experiments** and go back to the last commit. ⚠️ It throws your changes away. |
| `git switch web` | Go back to the real game. Run `git switch practice` to return. Commit or undo your changes first. |

Everything else about git is in [GIT-GUIDE.md](GIT-GUIDE.md).

**VS Code shortcuts** that make reading code much easier:

| Shortcut | What it does |
|---|---|
| Hover the mouse over a word | Shows what it is (its type and its comment) |
| **F12** | Jump to where something is defined |
| **Shift+F12** | Show everywhere something is used |
| **Ctrl+P** | Open a file by typing its name |
| **Alt+←** | Jump back to where you were |

---

## Lesson 1 – Where it all starts

📄 [Program.cs](Program.cs#L6-L37)

Every C# program starts somewhere. In this project it's `Program.cs`, written in the same "top-level" style as your old greeting program: the code just runs from top to bottom.

```csharp
const int FieldWidth = 100;   // columns the game uses
const int FieldHeight = 30;  // rows the game uses
```

- `//` starts a **comment**. The computer ignores it. It's a note for humans.
- `int` means a whole number.
- `const` means it can **never change**. Using names instead of raw numbers like `100` makes code easier to read.

```csharp
if (Console.IsOutputRedirected || Console.IsInputRedirected)
{
    Console.WriteLine("Star Swarm needs a real terminal window...");
    return;
}
```

- `if (condition) { ... }` runs the code inside the braces only when the condition is true.
- `||` means **OR**: true if either side is true.
- `return` stops the program right here.

```csharp
try
{
    new Game(FieldWidth, FieldHeight, GoodbyeMessage).Run();
}
finally
{
    Console.CursorVisible = true;
}
```

- `new Game(...)` **creates** a game object (more about this in Lesson 3). `.Run()` starts it.
- `try { } finally { }` means: "Run this, and **no matter what happens**, even a crash, run the `finally` part afterwards." Here that guarantees your terminal cursor comes back.

> Skip `Console.CancelKeyPress += (_, e) => ...` for now. It's a lambda, which you'll meet in Lesson 8.

**Try it**
1. Change the text of `GoodbyeMessage` near the top of the file, run the game, then quit with Q.
2. Change `FieldHeight` to `20`. What happens to the game? Which line of the title screen is gone? Change it back.

**Check yourself**
<details><summary>Why use <code>const int FieldWidth = 100</code> instead of typing 100 everywhere?</summary>
If you want to change the width, you change it in one place. A name like <code>FieldWidth</code> also tells the reader what the number means.
</details>
<details><summary>What would go wrong without <code>finally</code>?</summary>
If the game crashed, the cursor would stay hidden and your terminal colors could stay changed after the game closed.
</details>

---

## Lesson 2 – Variables and types

📄 [Player.cs](Player.cs#L6-L19)

A **variable** is a named box that holds a value. Its **type** says what kind of value fits in the box.

| Type | Holds | Example from the game |
|---|---|---|
| `int` | Whole numbers | `int Row` (the row the ship is drawn on) |
| `double` | Decimal numbers | `double X` (the ship moves smoothly between columns) |
| `bool` | `true` or `false` | `bool Alive` |
| `string` | Text | `"/A\\"` (the ship's picture) |
| `char` | One single character | `'A'` (single quotes) |

Three ways a value can be protected:

| Keyword | Meaning | Example |
|---|---|---|
| *(nothing)* | Can change any time | `public double X;` |
| `readonly` | Set once when the object is created, then fixed | `readonly int fieldWidth;` |
| `const` | Fixed forever, known before the program runs | `const double Speed = 30;` |

Now look at [Player.Update](Player.cs#L42-L64):

```csharp
if (Input.Left) X -= Speed * dt;
if (Input.Right) X += Speed * dt;
if (Input.Up) Y -= Speed * RowsPerColumn * dt;
if (Input.Down) Y += Speed * RowsPerColumn * dt;
X = Math.Clamp(X, 0, fieldWidth - Width);
```

- `X -= 5` is short for `X = X - 5`.
- Row 0 is at the **top** of the screen, so moving up makes `Y` smaller.
- `dt` is the time since the last update, about 1/30 of a second. `Speed * dt` means "30 columns per **second**". There's more about this in Lesson 9.
- `Math.Clamp(value, min, max)` keeps a number inside a range, so the ship can't leave the screen.

In [Player.cs:29](Player.cs#L29), `(int)Math.Round(X)` rounds the decimal and **casts** it to an `int`. The screen has whole columns, so drawing needs an `int`.

In [Player.cs:80](Player.cs#L80), `"/A\\"` uses `\\`. A backslash is special inside strings, so you type it twice to get one.

**Try it**
1. Change `Speed` to `60`. Then try `5`.
2. Change `FireCooldown` to `0.05`. (Why do you still only get 2 shots at a time? You'll find out in Lesson 4.)
3. Change the ship's look to `"<^>"` and its color to `ConsoleColor.Cyan`. The middle still shows an `A`! Look at the line below it to find out why, and fix that too.

**Check yourself**
<details><summary>Why is <code>X</code> a <code>double</code> but <code>Left</code> an <code>int</code>?</summary>
The ship moves a fraction of a column every update (30 × 1/30 = 1 column, but other speeds give fractions). Drawing on the screen needs a whole column number, so <code>Left</code> rounds it.
</details>
<details><summary>What's the difference between <code>'A'</code> and <code>"A"</code>?</summary>
<code>'A'</code> is a <code>char</code> (exactly one character). <code>"A"</code> is a <code>string</code> (text that happens to be one character long).
</details>

---

## Lesson 3 – Classes and objects

📄 [Bullet.cs](Bullet.cs)

This is the most important idea in C#:

- A **class** is a **blueprint**. `class Bullet` describes what every bullet has (a position and a speed) and what it can do (move, check for hits).
- An **object** is one **real thing** built from the blueprint with `new`. Every bullet on screen is a separate object.

The parts of a class:

```csharp
public class Bullet
{
    public readonly int X;          // FIELDS: data each bullet holds
    public double Y;

    public Bullet(int x, double y, double speedY, bool fromPlayer)   // CONSTRUCTOR: runs once, on "new"
    {
        X = x;
        Y = y;
        ...
    }

    public int Row => (int)Math.Round(Y);   // PROPERTY: looks like a field, but is calculated each time

    public void Update(double dt)            // METHOD: something a bullet can do
    {
        PrevY = Y;
        Y += SpeedY * dt;
    }
}
```

- `public` means other classes can use it. `private` (or no keyword) means only this class can.
- `=>` is a short way to write a property or method that's just one line.

Here is where bullets get **created**, in [Game.cs:148-150](Game.cs#L148-L150):

```csharp
bullets.Add(new Bullet(player.Left + 1, player.Row - 1, PlayerBulletSpeed, fromPlayer: true));
```

The values in the brackets go into the constructor's parameters in order. `fromPlayer: true` is a **named argument**. The name is only there to make the code easier to read.

**Try it**
1. In [Game.cs](Game.cs#L16), change `PlayerBulletSpeed` from `-35` to `-70`. Why is it negative?
2. Change `MaxPlayerBullets` from `2` to `6`.
3. Find the other place a `new Bullet(...)` is created. Hint: select the word `Bullet` and press **Shift+F12**. Who fires that one?

**Check yourself**
<details><summary>If there are 5 bullets on screen, how many <code>Bullet</code> classes and how many <code>Bullet</code> objects exist?</summary>
One class (the blueprint), five objects.
</details>
<details><summary>Why is the speed negative?</summary>
Row 0 is the top of the screen, so going <b>up</b> means the row number gets <b>smaller</b>.
</details>
<details><summary>What does <code>readonly</code> stop you from doing?</summary>
Changing the value after the constructor finishes. A bullet's column <code>X</code> never changes, so it's readonly. <code>Y</code> changes every frame, so it isn't.
</details>

---

## Lesson 4 – Methods and decisions

📄 [Player.TryFire](Player.cs#L67-L72) and 📄 [Bullet.Hits](Bullet.cs#L34-L40)

A **method** is a named piece of code you can call. It can take **parameters** (inputs) and **return** a value (output).

```csharp
public bool TryFire(int bulletsOnScreen, int maxBullets)
//     ^^^^ returns true/false    ^^^ two inputs
{
    if (!Alive || !Input.Fire || cooldown > 0 || bulletsOnScreen >= maxBullets) return false;
    cooldown = FireCooldown;
    return true;
}
```

**Operators for making decisions:**

| Operator | Meaning | | Operator | Meaning |
|---|---|---|---|---|
| `==` | equals | | `&&` | AND (both true) |
| `!=` | not equal | | `\|\|` | OR (at least one true) |
| `<` `>` `<=` `>=` | comparisons | | `!` | NOT (flips true/false) |

The pattern above is called an **early return**: check all the reasons to say "no" first, then do the real work.

Now read `Bullet.Hits`. It answers: "Did this bullet touch something at this position?"

```csharp
if (X < left || X >= left + width) return false;   // not in the right columns → miss
int top = (int)Math.Round(Math.Min(PrevY, Y));
int bottom = (int)Math.Round(Math.Max(PrevY, Y));
return row >= top && row <= bottom;                 // did it pass through that row?
```

A bullet can jump more than one row per update. So instead of checking only where it **is**, the code checks every row it **passed through** since last time.

**Try it**
1. Write your **first method yourself**. Add this property to `Player`:
   ```csharp
   public int Center => Left + 1;
   ```
   Then in [Game.cs:150](Game.cs#L150), replace `player.Left + 1` with `player.Center`. Run it. The game should behave exactly the same.
2. Answer the question from Lesson 2: why only 2 shots, even with a tiny cooldown?

**Check yourself**
<details><summary>List the reasons <code>TryFire</code> returns <code>false</code>.</summary>
The ship is dead, Space isn't held, the cooldown hasn't run out, or there are already too many player bullets on screen.
</details>
<details><summary>What does <code>!Input.Fire</code> mean?</summary>
"Fire is NOT pressed."
</details>

---

## Lesson 5 – Enums and switch

📄 [Enemy.cs](Enemy.cs)

An **enum** is a type with a fixed list of named choices, so you can't make a typo like `"Comander"`:

```csharp
public enum EnemyType { Drone, Striker, Commander }
```

A **switch expression** picks a value based on which choice it is ([Enemy.cs:45-50](Enemy.cs#L45-L50)):

```csharp
int BasePoints => Type switch
{
    EnemyType.Commander => 150,
    EnemyType.Striker => 80,
    _ => 50,               // _ means "anything else"
};
```

The **ternary operator** `condition ? a : b` is a one-line if/else ([Enemy.cs:53](Enemy.cs#L53)):

```csharp
public int Points => State == EnemyState.InFormation ? BasePoints : BasePoints * 2;
```

In words: "If it's in formation, it's worth BasePoints. Otherwise it's worth double."

### The big idea: a state machine

Each enemy is always in exactly **one** state, and [Enemy.Update](Enemy.cs#L94-L140) does something different for each one using a `switch` statement:

```
          spawn
            │
            ▼
       ┌─────────┐   reached slot   ┌─────────────┐
       │Returning│ ───────────────▶ │ InFormation │
       └─────────┘                  └─────────────┘
            ▲                              │ Formation picks it
            │ fell off the bottom          ▼
            │                        ┌─────────┐
            └─────────────────────── │ Diving  │
                                     └─────────┘
```

State machines are used everywhere in games: enemies, menus, even the whole game (see `GameState` in Lesson 10).

Animation trick ([Enemy.cs:65](Enemy.cs#L65)): `%` is **remainder**. `(int)(time * 3) % 2` counts 0, 1, 0, 1… three times per second, which flips between the two pictures.

**Try it**
1. Make Commanders worth `500` points. The title screen still says 150. Can you find where that's written? (Try **Ctrl+Shift+F** and search for `COMMANDER`.)
2. Give Strikers a new look, like `"/W\\"` and `"\\W/"`, and a new color.
3. Change `* 3` in `Glyph` to `* 10`. What happens?

**Check yourself**
<details><summary>Why is an enum better than using strings like <code>"Drone"</code>?</summary>
The compiler catches typos, VS Code can auto-complete the choices, and you can see every possible value in one place.
</details>
<details><summary>Trace an enemy's states from the moment a wave starts until it's back home after a dive.</summary>
Returning (flying in) → InFormation → Diving → (falls off the bottom) Returning → InFormation.
</details>

---

## Lesson 6 – Static and the keyboard

📄 [Input.Console.cs](Input.Console.cs#L25-L66)

Usually you make objects with `new`. A **`static`** class is different: there's only **one** copy, shared by everyone, and you use it through the class name, as in `Input.Left` and `Input.Update()`. That makes sense here because there's only one keyboard.

A **`while` loop** repeats as long as its condition is true:

```csharp
while (Console.KeyAvailable)            // as long as there are keys waiting...
{
    switch (Console.ReadKey(intercept: true).Key)
    {
        // stacked cases: either key does the same thing. "break" means "done, leave the switch"
        case ConsoleKey.LeftArrow: case ConsoleKey.A: tapLeft = true; break;
        ...
    }
}
```

Two kinds of keys:
- **Held** keys (`Left`, `Right`, `Up`, `Down`, `Fire`) stay `true` while you hold them, for smooth movement.
- **Press** keys (`Start`, `Pause`, `Quit`) count once per press and are then cleared, so one press of P pauses only once.

> `[DllImport("user32.dll")]` and `0x25` (a number written in hexadecimal) let C# ask Windows directly whether a key is held. This is advanced, so you only need to know it exists.

**Try it**
1. Make **R** start the game, just like Enter. Add `case ConsoleKey.R:` right after `case ConsoleKey.Enter:`.
2. Make **F** fire, just like Space. Tapping F works now, but holding it isn't smooth.
3. Make holding F smooth too. *Hint:* look at how `VK_W` is used. The number for F is `0x46`.

<details><summary>Solution for 3</summary>
Add <code>VK_F = 0x46</code> to the list of <code>VK_</code> numbers, and change the Fire line to <code>Fire = tapFire || IsDown(VK_SPACE) || IsDown(VK_F);</code>
</details>

**Check yourself**
<details><summary>Why read keys in a <code>while</code> loop instead of reading just one?</summary>
Several keys can pile up between frames. Reading them all keeps the input current and stops them from being printed on screen.
</details>
<details><summary>Why is <code>Input</code> static, but <code>Player</code> isn't?</summary>
There's only ever one keyboard, but a class like <code>Bullet</code> needs many objects. (<code>Player</code> could be static too, but objects make it easy to add a second player later.)
</details>

---

## Lesson 7 – Arrays and loops

📄 [Starfield.cs](Starfield.cs) and 📄 [Renderer.cs](Renderer.cs)

An **array** is a fixed-size row of boxes, numbered from **0**:

```csharp
stars = new Star[count];                 // make 35 empty slots
for (int i = 0; i < count; i++)          // i = 0, 1, 2 ... 34
{
    stars[i] = new Star { X = ..., Y = ..., Speed = ... };   // object initializer
}
```

The two main loops:

| Loop | Use it when | Example |
|---|---|---|
| `for (int i = 0; i < n; i++)` | You need the position number | Filling the array above |
| `foreach (var star in stars)` | You just want each item | [Starfield.Update](Starfield.cs#L32-L43) |

`var` lets C# work out the type for you (here, `Star`).

`int count = 35` in the constructor is a **default parameter**. If the caller doesn't pass a value, it's 35.

### 2D arrays: the screen

[Renderer.cs](Renderer.cs#L13-L14) stores the whole screen as a **grid**:

```csharp
readonly char[,] chars;            // chars[x, y] = the character at column x, row y
```

[Renderer.Clear](Renderer.cs#L25-L33) uses **nested loops** (a loop inside a loop) to visit every cell: for every row, go through every column.

**Double buffering:** each frame, the game first draws everything into this grid (in memory, which is invisible and fast), then [Present](Renderer.Console.cs#L47-L92) copies it to the terminal in one go. That's why the game doesn't flicker.

[Renderer.Put](Renderer.cs#L36-L41) checks bounds first. Writing outside an array **crashes** the program (`IndexOutOfRangeException`).

`try { } catch { }` handles errors. If the window is resized mid-draw, the error is **caught** and the game carries on instead of crashing.

**Try it**
1. In [Game.cs](Game.cs#L46), pass a third value: `new Starfield(width, height, 120)`.
2. Change the star character `'.'` to `'+'`.
3. For fun, in `Renderer.Clear`, change `' '` to `':'`. Now you can see the buffer. Change it back!
4. Temporarily delete the bounds check line in `Put` and run the game. What happens when stars or enemies go off-screen? Then use `git restore Renderer.cs`.

**Check yourself**
<details><summary>An array has 35 items. What's the index of the last one?</summary>
34, because counting starts at 0.
</details>
<details><summary>Why draw into memory first instead of straight to the terminal?</summary>
Writing to the terminal is slow, and you'd see half-drawn frames (flicker). Drawing to memory first, then copying it all at once, looks smooth.
</details>

---

## Lesson 8 – Lists and LINQ

📄 [Formation.cs](Formation.cs)

A **`List<T>`** is like an array that can **grow and shrink**. The `<Enemy>` part says what type it holds.

```csharp
public readonly List<Enemy> Enemies = new();
Enemies.Clear();                     // remove everything
Enemies.Add(new Enemy(...));         // add one to the end
Enemies.Count                        // how many are in it
```

Arrays are good when the size never changes (the 35 stars). Lists are good when things come and go (enemies, bullets).

Read [Formation.Spawn](Formation.cs#L42-L67). It uses nested `for` loops to build the grid, plus:
- `if / else if / else` to pick the enemy type for each row.
- `continue`, which means "skip the rest of this loop and go to the next item". It's used to leave the corner slots of the top row empty.

### Lambdas and LINQ

A **lambda** is a tiny function written inline: `e => e.State == EnemyState.InFormation`. Read it as "given an enemy `e`, is it in formation?"

**LINQ** methods take lambdas and answer questions about a whole list ([Formation.cs:83-87](Formation.cs#L83-L87)):

```csharp
int outOfFormation = Enemies.Count(e => e.State != EnemyState.InFormation);   // how many match?
var candidates = Enemies.Where(e => e.State == EnemyState.InFormation).ToList(); // only the matches
```

The first line does the same thing as this longer loop:

```csharp
int outOfFormation = 0;
foreach (var e in Enemies)
{
    if (e.State != EnemyState.InFormation) outOfFormation++;
}
```

`Math.Sin` makes the side-to-side sway in [SlotX](Formation.cs#L32-L37). A sine wave smoothly goes −1 → 1 → −1 forever.

**Try it**
1. Change `Rows = 4` to `Rows = 5`. Where do the extra enemies come from? (Look at the `else`.)
2. Make the top row full of Commanders: remove the `if (col < 2 || col > 5) continue;` line.
3. Change `SwayAmount` to `20`. How big can it get before aliens would leave the screen? Work it out from the numbers in `SlotX`.

   <details><summary>Answer</summary>
   The grid is 7 × 6 + 3 = 45 columns wide and the screen has 100, so there are (100 − 45) / 2 = 27.5 free columns on each side. Up to 27 fits. Above that, the constructor switches to narrow spacing by itself.
   </details>

4. Rewrite `Enemies.Count(...)` as the `foreach` loop shown above, run it, and confirm it still works.

**Check yourself**
<details><summary>When would you pick a <code>List</code> over an array?</summary>
When the number of items changes while the program runs, like bullets being fired and destroyed.
</details>
<details><summary>Read this out loud: <code>bullets.Where(b => b.FromPlayer && b.Alive)</code></summary>
"The bullets that are from the player and still alive."
</details>

---

## Lesson 9 – The game loop

📄 [Game.Run](Game.Console.cs#L13-L40)

Every video game ever made has a loop like this at its heart:

```
while the game is running:
    1. read input       (Input.Update)
    2. update the world (Update: move things, check hits)
    3. draw a frame     (Draw)
    4. wait a moment
```

It runs about **30 times per second** (`Dt = 1.0 / 30.0`).

`Stopwatch` measures real time. The `accumulated` variable in [Game.Advance](Game.cs#L59-L68) makes sure the game logic always runs in **equal steps of `Dt`**, even if the computer is briefly slow. That's called a **fixed timestep**.

### Why everything is multiplied by `dt`

`X += Speed * dt` means 30 columns **per second**, whatever the frame rate. If you forgot `dt` and wrote `X += Speed`, the ship would move 30 columns **per frame**, 900 columns per second!

**Try it**
1. Change `Dt` to `1.0 / 10.0` (10 updates per second). Run it. The game looks choppier, but **does the ship still cross the screen in the same time?** That's `dt` doing its job.
2. While `Dt` is still `1.0 / 10.0`, notice bullets still hit enemies even though they jump 3–4 rows per update. That's thanks to the swept check in `Bullet.Hits` from Lesson 4. Change `Dt` back.

**Check yourself**
<details><summary>What are the 3 main steps of a game loop?</summary>
Read input, update the world, draw.
</details>
<details><summary>Why multiply speeds by <code>dt</code>?</summary>
So things move at the same speed in seconds no matter how many updates happen per second.
</details>

---

## Lesson 10 – Following one bullet

📄 [Game.cs](Game.cs)

`Game` is the "boss" class that owns all the other objects. Its fields ([Game.cs:20-38](Game.cs#L20-L38)) hold one `Player`, one `Formation`, a `List<Bullet>`, a score and so on.

The whole game is also a state machine. See `GameState` and the `switch` in [Game.Update](Game.cs#L72-L116): Title → Playing ⇄ Paused → GameOver → Playing…

### Follow the journey of one shot

Use **F12** to jump along as you read each step:

| Step | What happens | Where |
|---|---|---|
| 1 | You hold Space, so `Input.Fire` becomes `true` | `Input.Update` |
| 2 | `player.TryFire(...)` says yes | [Game.cs:148-150](Game.cs#L148-L150) |
| 3 | `new Bullet(...)` is created and added to the `bullets` list | same line |
| 4 | Every update, `bullet.Update(dt)` moves it up | [Game.cs:176-180](Game.cs#L176-L180) |
| 5 | `CheckCollisions` asks `bullet.Hits(enemy...)` for each enemy | [Game.cs:205-219](Game.cs#L205-L219) |
| 6 | On a hit: `bullet.Alive = false` and `DestroyEnemy(enemy)` | same |
| 7 | `DestroyEnemy` adds an `Explosion` and calls `AddScore` | [Game.cs:261-266](Game.cs#L261-L266) |
| 8 | `RemoveAll(b => !b.Alive)` deletes dead bullets from the list | [Game.cs:184](Game.cs#L184) |
| 9 | `Draw` draws every bullet still alive as `|` | [Game.cs:318-322](Game.cs#L318-L322) |

### An important rule

Never remove items from a list **while a `foreach` is looping over it**. C# throws an error. That's why the game marks things `Alive = false` during the loop, then removes them all afterwards with `RemoveAll`.

**Try it**
1. **Debug display.** Add this line at the end of [DrawHud](Game.cs#L337-L353):
   ```csharp
   renderer.Text(0, height - 1, $"bullets:{bullets.Count} enemies:{formation.Enemies.Count}", ConsoleColor.DarkGray);
   ```
   Now you can watch the lists grow and shrink live. Real game developers do this all the time.
2. Change `ExtraLifeEvery` to `1000` and watch extra ships appear. (Handy for testing!)
3. Change `respawnTimer = 1.5` in `KillPlayer` to `5`.

**Check yourself**
<details><summary>Why set <code>Alive = false</code> instead of removing the bullet right away?</summary>
The code is in the middle of a <code>foreach</code> over the list, and changing a list while looping over it causes an error. Marking it first and removing it later is safe.
</details>
<details><summary>Which class decides how many points a kill is worth, and which class adds them to the score?</summary>
<code>Enemy.Points</code> decides. <code>Game.AddScore</code> adds them (and gives extra lives).
</details>

---

## Lesson 11 – Text and formatting

📄 [Game.DrawHud](Game.cs#L337-L353) and [Game.DrawTitle](Game.cs#L355-L387)

**String interpolation:** put `$` before a string and use `{ }` to drop values inside:

```csharp
$"WAVE {wave}"            // → "WAVE 3"
$"SCORE {score:D6}"       // → "SCORE 001250"  (D6 = at least 6 digits, padded with zeros)
$"{points,3} PTS"         // → " 80 PTS"       (,3 = at least 3 characters wide)
```

Other useful string tools in the code:
- `name.PadRight(12)` adds spaces on the right until the text is 12 characters long, so columns line up.
- `string.Concat(Enumerable.Repeat("A ", lives))` repeats `"A "` once per life, giving the ship icons.

**Try it**
1. Show the score with 8 digits instead of 6.
2. Add your own name to the title screen with `renderer.TextCentered(...)`.
3. Change `"G A M E   O V E R"` to your own message.

---

## Lesson 12 – Capstone projects

You now know enough C# to add real features. Try these **without looking at the solution first**. Use the hints, F12 and the earlier lessons. Do them on your `practice` branch and commit each one that works:

```
git add .
git commit -m "Add triple shot"
```

Proud of one? Part 3 of [GIT-GUIDE.md](GIT-GUIDE.md) shows how to put it in the real game, on the web and on your phone.

### ⭐ Project A: Triple shot (easy)
Fire three bullets side by side instead of one.

*Hint:* find where the player's bullet is created (Lesson 10, step 3).

<details><summary>Solution</summary>

In `Game.UpdatePlaying`:
```csharp
if (player.TryFire(playerShots, MaxPlayerBullets))
{
    bullets.Add(new Bullet(player.Left,     player.Row - 1, PlayerBulletSpeed, fromPlayer: true));
    bullets.Add(new Bullet(player.Left + 1, player.Row - 1, PlayerBulletSpeed, fromPlayer: true));
    bullets.Add(new Bullet(player.Left + 2, player.Row - 1, PlayerBulletSpeed, fromPlayer: true));
}
```
Also raise `MaxPlayerBullets` to `6`. Otherwise one volley of 3 bullets already passes the limit of 2, and you can't fire again until most of them are gone.
</details>

### ⭐⭐ Project B: Save the high score to a file (medium)
Right now the high score is forgotten when you close the game. Save it to `highscore.txt` and load it at startup.

*New C#:* `File.Exists(path)`, `File.ReadAllText(path)`, `File.WriteAllText(path, text)`, `int.TryParse(text, out int number)`.

<details><summary>Solution</summary>

In `Game.cs`, add a constant:
```csharp
const string HighScoreFile = "highscore.txt";
```
At the end of the `Game` constructor, load it:
```csharp
if (File.Exists(HighScoreFile) && int.TryParse(File.ReadAllText(HighScoreFile), out int saved))
    highScore = saved;
```
In `UpdatePlaying`, save it when the game ends:
```csharp
if (gameOverTimer <= 0)
{
    state = GameState.GameOver;
    File.WriteAllText(HighScoreFile, highScore.ToString());
}
```
Add `highscore.txt` to `.gitignore` so your score doesn't get uploaded.

This works in the terminal. The browser version still forgets the score when you reload the page, because a web page can't keep files that way.
</details>

### ⭐⭐ Project C: Tough Commanders (medium)
Make Commanders take **2 hits**, and change their color after the first hit.

*Hint:* each enemy needs a new field to remember its health. Then change what happens on a hit in `CheckCollisions`.

<details><summary>Solution</summary>

In `Enemy.cs`, add a field and set it in the constructor:
```csharp
public int Health;
// inside the constructor:
Health = type == EnemyType.Commander ? 2 : 1;
```
Change the Commander's color line:
```csharp
EnemyType.Commander => Health == 2 ? ConsoleColor.Yellow : ConsoleColor.Red,
```
In `Game.CheckCollisions`, replace the hit code:
```csharp
if (bullet.Hits(enemy.Left, Enemy.Width, enemy.ScreenRow))
{
    bullet.Alive = false;
    enemy.Health--;
    if (enemy.Health <= 0) DestroyEnemy(enemy);
    break;
}
```
</details>

### ⭐⭐⭐ Project D: Your own enemy type (harder)
Invent a fourth enemy, for example a fast "Scout" worth 300 points.

*Checklist:*
1. Add it to `enum EnemyType`.
2. Add a case for it in `BasePoints`, `Color` and `Glyph`.
3. Place some in `Formation.Spawn`.
4. Add it to the title screen legend in `DrawTitle`.
5. *(Bonus)* Make it dive faster. Look at how `StartDive` gets its `speed`.

No solution for this one. It's yours!

### ⭐ Project E: A fence for the ship (easy)
Right now the ship can fly all the way up to the top row of aliens. Make a rule: it may only use the bottom half of the screen.

*Hint:* the ship gets its highest and lowest row when it's created, in the `Game` constructor.

<details><summary>Solution</summary>

```csharp
player = new Player(width, height / 2, bottomRow: height - 2);
```
Play both ways. Which one is more fun? That's called game design, and you're the boss.
</details>

### ⭐⭐⭐ Project F: Power-ups (harder)
Sometimes a destroyed alien drops a green `+`. Catch it and you get a 5-second shield.

*Checklist:*
1. Make a new file `PowerUp.cs` with a class `PowerUp`. `Bullet.cs` is a good example: it also has a column, a row and an `Update`.
2. Give `Game` a `List<PowerUp>`, next to `bullets`.
3. In `DestroyEnemy`, drop one about 1 in 10 times. `Random.Shared.Next(10)` gives a number from 0 to 9.
4. In `UpdatePlaying`, move them, check if the ship catches one, and remove the ones that are gone.
5. Draw them in `DrawPlayfield`, and clear the list when a new wave starts.

Try at least steps 1 and 2 before you look.

<details><summary>Solution</summary>

The new file `PowerUp.cs`:
```csharp
namespace StarSwarm;

/// <summary>A falling prize. Catch it to get a shield.</summary>
public class PowerUp
{
    const double FallSpeed = 8;   // rows per second

    public readonly int X;
    public double Y;
    public bool Alive = true;

    public PowerUp(int x, double y)
    {
        X = x;
        Y = y;
    }

    public int Row => (int)Math.Round(Y);

    public void Update(double dt) => Y += FallSpeed * dt;

    public void Draw(Renderer r) => r.Put(X, Row, '+', ConsoleColor.Green);
}
```
In `Game.cs`, next to the other lists:
```csharp
readonly List<PowerUp> powerUps = new();
```
At the end of `DestroyEnemy`:
```csharp
if (Random.Shared.Next(10) == 0)
    powerUps.Add(new PowerUp(enemy.Left + 1, enemy.ScreenRow));
```
In `UpdatePlaying`, right after `CheckCollisions();`:
```csharp
foreach (var powerUp in powerUps)
{
    powerUp.Update(dt);
    if (powerUp.Y >= height) powerUp.Alive = false;

    bool sameColumn = powerUp.X >= player.Left && powerUp.X < player.Left + Player.Width;
    bool closeEnough = Math.Abs(powerUp.Row - player.Row) <= 1;
    if (player.Alive && sameColumn && closeEnough)
    {
        powerUp.Alive = false;
        player.Invulnerable = 5;
    }
}
powerUps.RemoveAll(p => !p.Alive);
```
In `DrawPlayfield`, right before `player.Draw(renderer);`:
```csharp
foreach (var powerUp in powerUps) powerUp.Draw(renderer);
```
In `NextWave`, right after `bullets.Clear();`:
```csharp
powerUps.Clear();
```
To test it faster, change `Next(10)` to `Next(2)` for a while.
</details>

---

## Lesson 13 – One game, two versions

📄 [web/Game.Web.cs](web/Game.Web.cs) and 📄 [web/Input.Web.cs](web/Input.Web.cs)

Your game runs in a terminal **and** in a browser, but the rules are written only once. How?

**`partial`** lets you split one class over several files. C# glues them together when it builds:

| Class | Shared part | Terminal part | Browser part |
|---|---|---|---|
| `Game` | [Game.cs](Game.cs) | [Game.Console.cs](Game.Console.cs) | [web/Game.Web.cs](web/Game.Web.cs) |
| `Input` | [Input.cs](Input.cs) | [Input.Console.cs](Input.Console.cs) | [web/Input.Web.cs](web/Input.Web.cs) |
| `Renderer` | [Renderer.cs](Renderer.cs) | [Renderer.Console.cs](Renderer.Console.cs) | [web/Renderer.Web.cs](web/Renderer.Web.cs) |

The terminal game uses the shared and terminal parts. The web game uses the shared and browser parts. This line in `web/StarSwarm.Web.csproj` borrows the shared files from the main folder:

```xml
<Compile Include="../*.cs" Exclude="../*.Console.cs;../Program.cs" LinkBase="Shared" />
```

**The same loop, turned around.** In Lesson 9, `Run` had its own `while` loop. A browser doesn't allow that, because the page would freeze. Instead, the browser calls `NextFrame` about 60 times per second. Both end up in the same `Advance` method.

**Nullable types.** In `Input.cs` you'll find:

```csharp
public static double? TargetX, TargetY;
```

The `?` means "a number, **or nothing**". Nothing is written as `null`. Here it means "no finger on the screen". `Player.Update` checks for it like this:

```csharp
if (Input.TargetX is double column)   // only if there is a number; call it "column"
```

**Try it** (run it with `dotnet run --project web`, then open http://localhost:5029)
1. Change `Speed` in `Player.cs`. Run the terminal version and the web version. Why did both change?
2. Change `Tagline` in `web/Game.Web.cs`. Why does only the web version change?
3. Follow one key press with **F12**: start at `KeyDown` in `web/Input.Web.cs` and see how it ends up moving the ship in `Player.Update`.

**Check yourself**
<details><summary>You want to add a new kind of alien. Do you have to write it twice?</summary>
No. Aliens are in the shared files, so both versions get it.
</details>
<details><summary>Why does <code>Input</code> need a different file for each version?</summary>
The terminal asks Windows which keys are down. The browser tells the game when a key or a finger goes down or up. The shared part only says <i>what</i> is pressed, not <i>how</i> we found out.
</details>
<details><summary>What's the difference between <code>0</code> and <code>null</code> for <code>TargetX</code>?</summary>
<code>0</code> is a real place: the left edge of the screen. <code>null</code> means there is no finger at all.
</details>

---

## C# words cheat sheet

| Word | Meaning | First seen |
|---|---|---|
| variable | A named box holding a value | Lesson 2 |
| type | What kind of value: `int`, `double`, `bool`, `string`, `char` | Lesson 2 |
| `const` / `readonly` | Can never change / set once in the constructor | Lesson 2 |
| class | A blueprint | Lesson 3 |
| object | One thing built from a class with `new` | Lesson 3 |
| constructor | Code that runs when an object is created | Lesson 3 |
| field | Data stored in an object | Lesson 3 |
| property | Looks like a field, but is calculated (`=>`) | Lesson 3 |
| method | A named action; can take parameters and return a value | Lesson 4 |
| `public` / `private` | Usable by other classes / only inside this class | Lesson 3 |
| `enum` | A fixed list of named choices | Lesson 5 |
| `switch` | Do different things for different values | Lesson 5 |
| state machine | Something that is always in exactly one state | Lesson 5 |
| `static` | Belongs to the class itself; only one copy | Lesson 6 |
| array | A fixed-size numbered list, starting at 0 | Lesson 7 |
| `List<T>` | A list that can grow and shrink | Lesson 8 |
| lambda | A tiny inline function: `x => x > 5` | Lesson 8 |
| LINQ | List questions like `Where`, `Count`, `RemoveAll` | Lesson 8 |
| game loop | Input → update → draw, forever | Lesson 9 |
| `dt` | Time since the last update; makes speed per second | Lesson 9 |
| `try` / `catch` / `finally` | Handle errors / always run cleanup | Lessons 1, 7 |
| `partial` | One class, split over several files | Lesson 13 |
| `double?` | A number that can also be `null` (nothing) | Lesson 13 |
