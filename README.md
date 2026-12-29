# Knightfall-OOP

A small turn-based battle game for the console, written in C# to practise object-oriented programming. You play a Knight facing an enemy named Krayon.

## Features

- Main menu with Play, Options (placeholder) and Exit
- One battle round: the Knight attacks, then Krayon strikes back
- Health and damage tracking
- A special ability that needs at least 100 XP and restores 20 health

## OOP concepts used

| Concept | Where |
| --- | --- |
| Abstraction | `Character` is an abstract base class |
| Inheritance | `Player` and `Enemy` derive from `Character` |
| Encapsulation | A character’s name and XP are private fields |
| Method overriding | `Character.ToString()` returns the character’s name |

## How to run

Requirements: Windows, Visual Studio and .NET Framework 4.7.2.

1. Clone the repository:
   ```
   git clone https://github.com/SiddhantSharma0904/Knightfall-OOP.git
   ```
2. Open `CA-1.csproj` (or `CA-1.slnx` in a recent Visual Studio).
3. Press `Ctrl + F5`.
4. Enter `1` to play.

## Project structure

| File | Purpose |
| --- | --- |
| `Program.cs` | Menu and battle flow |
| `Character.cs` | Shared health, XP and combat logic |
| `Player.cs` | Player and weapon classes |
| `Enemy.cs` | Enemy class |

## Planned improvements

- Repeat turns until one side is defeated
- Let the player choose an action each turn
- Make weapons set the attack damage
- Build the Options menu

## Author

Siddhant Sharma · [GitHub](https://github.com/SiddhantSharma0904)
