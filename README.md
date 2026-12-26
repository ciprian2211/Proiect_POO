# Proiect_POO — Wordscapes Clone

A **Wordscapes-style** crossword and word-connecting desktop game written in **C#** with **Windows Forms (.NET 8)**, developed as a final project for an **Object-Oriented Programming (OOP / POO)** class.

## Features

- **Dynamic crossword generation**: Selects a random base word from a Romanian dictionary, finds valid sub-words (3+ letters), and automatically arranges up to `7` intersecting words on a grid with collision and spacing checks.
- **Interactive letter wheel**: Click and drag across letters arranged in a circle to connect them into words, complete with a live drag trail and current-word preview.
- **Progressive levels & timer**: Base word length scales with the player's level (`min(2 + level, 7)`), with a countdown timer of `60 × level` seconds. Reaching zero triggers Game Over and resets progress.
- **Scoring & hints**:
  - Finding a word awards **10 points per letter**.
  - **Random Hint (`SugestieAleatorie` — 10 pts)**: Reveals a random hidden letter on the grid (including intersections).
  - **Specific Hint (`SugestieSpecifica` — 20 pts)**: Lets you click any hidden cell on the grid to reveal its letter.
- **Persistent saves (`config.json`)**: Automatically saves and loads player progress (name, level, score), game state, and visual preferences. Entering the same player name resumes your run; entering a different name starts a new one.
- **Visual customization**: A dedicated **Config** window lets you customize the font size and background/tile color across the UI, crossword grid, and letter wheel.

## OOP Concepts Demonstrated

- **Singleton Pattern**: `Configurare.getInstance()` centralizes global configuration (font size, background color) and save-data creation/restoration.
- **Abstraction & Polymorphism**: Abstract `Hint` base class with two concrete implementations: `SugestieAleatorie` and `SugestieSpecifica`.
- **Encapsulation & Separation of Concerns**: Logic is split across domain, persistence, and UI classes rather than living entirely in the form.
- **Events & Delegates**: `Game` exposes `TimpActualizat` and `TimpExpirat` events (`Action`) to notify `Form1` of timer updates without tightly coupling the UI to the timer logic.

## Project Structure

```text
Proiect_POO/
├── Proiect_POO.sln
└── Proiect_POO/
    ├── Proiect_POO.csproj
    ├── Program.cs          # Application entry point
    ├── Form1.cs            # Main game form (custom GDI+ rendering & mouse input)
    ├── Config.cs           # Settings dialog (font size & background color)
    ├── GameManager.cs      # Game class & CuvantGrila (grid generation, timer, checks)
    ├── Dictionary.cs       # Loads cuvinte_ro.txt, picks base words, validates sub-words
    ├── Player.cs           # Player name, score, and level progression
    ├── Hint.cs             # Abstract Hint + SugestieAleatorie & SugestieSpecifica
    ├── Celule.cs           # Hitbox models (Celule for grid cells, BulaHitbox for wheel letters)
    ├── Configurare.cs      # Singleton configuration & DateSalvare DTO
    └── SaveManager.cs      # JSON serialization/deserialization to config.json
```

## Tech Stack

- **Language:** C#
- **Framework:** .NET 8 (`net8.0-windows`)
- **UI & Rendering:** Windows Forms with custom GDI+ painting (`Graphics`, `Bitmap`, `Pen`, `SolidBrush`)
- **Persistence:** `System.Text.Json`

## Getting Started

### Prerequisites
- **Windows**
- **.NET 8 SDK** (or Visual Studio 2022 with the *.NET desktop development* workload)

### Required Runtime Files

The executable expects these two assets in its working/output directory (e.g., `bin/Debug/net8.0-windows/`), as they are not included in the repository:
- `cuvinte_ro.txt` — Romanian dictionary file containing one word per line.
- `imagine_fundal.jpg` — Background image rendered behind the game panel.

### Build & Run

Using Visual Studio:
1. Open `Proiect_POO.sln`.
2. Ensure `cuvinte_ro.txt` and `imagine_fundal.jpg` are in the output directory.
3. Press **F5** to build and run.

Or via the .NET CLI:

```bash
dotnet run --project Proiect_POO/Proiect_POO.csproj
```

## How to Play

1. Enter your player name and click **Start**.
2. Drag your mouse across the letters in the bottom wheel to spell words that fit the crossword grid.
3. Release the mouse button to submit the word (a beep plays if the word is invalid or already found).
4. Use **Random Hint** (10 pts) or **Specific Hint** (20 pts) if you get stuck.
5. Complete all words in the grid before the timer runs out to advance to the next level.
6. Open the **Config** menu item anytime to adjust the font size and color theme.
