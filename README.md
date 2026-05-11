# ❌⭕ Tic Tac Toe Game

A simple Tic Tac Toe game developed using **C# Windows Forms**.

Play against the computer, choose your side (X or O), and try to win before the AI does.

---

# 🎮 Features

✅ Player vs Computer gameplay
✅ Choose X or O
✅ Random AI opponent
✅ Win / Lose / Draw detection
✅ Restart system
✅ Simple and clean Windows Forms interface

---

# 🛠 Technologies Used

* C#
* .NET Windows Forms
* LINQ
* Object-Oriented Programming (OOP)

---

# 📂 Project Structure

```bash id="ttj2gs"
TicTacToe/
│
├── Form1.cs
├── Form1.Designer.cs
├── Program.cs
└── README.md
```

---

# 🚀 Gameplay

At the start of the game, the player chooses:

```text id="j6fk5t"
X or O
```

The player and computer take turns placing symbols on the board.

The game ends when:

* A player gets 3 in a row
* The board is full (Draw)

---

# 🎯 Controls

| Action         | Description      |
| -------------- | ---------------- |
| Mouse Click    | Place X or O     |
| Restart Button | Start a new game |

---

# 🧠 Game Logic

## 👤 Player Move

The player clicks an empty button on the board.

---

## 🤖 Computer Move

The computer randomly selects an empty cell.

```csharp id="rz2h4t"
rand.Next(buttons.Count)
```

---

## 🏆 Winner Detection

The game checks:

* Rows
* Columns
* Diagonals

Example:

```text id="m57wzx"
X X X
```

or

```text id="u0x8fv"
O O O
```

---

# ⚙️ Main Functions

## `AskPlayerChoice()`

Lets the player choose X or O.

---

## `ButtonClick()`

Handles:

* Player moves
* Winner checks
* Draw checks
* Computer moves

---

## `ComputerMove()`

Selects a random empty cell for the AI.

---

## `CheckWinner()`

Checks all winning combinations.

---

## `ResetGame()`

Clears the board and starts a new game.

---

# ▶️ Running the Game

## Requirements

* Visual Studio 2022
* .NET Windows Forms support

---

## Run Steps

1. Open the project in Visual Studio
2. Build the solution
3. Run the application

---

# 📸 Example Gameplay

```text id="o6kpqe"
Player: X
Computer: O

X | O | X
---------
O | X | O
---------
X |   | O
```

Result:

```text id="31h7pv"
You win!
```

---

# 🎨 User Interface

The game uses:

* Windows Forms buttons
* MessageBox dialogs
* Simple grid layout

---

# 📈 Possible Improvements

Future ideas:

* 🧠 Smarter AI (Minimax Algorithm)
* 🎵 Sound effects
* 🌙 Dark mode
* 🏆 Score tracking
* 🌐 Online multiplayer
* 🎨 Better UI design
* ⏱ Timer mode

---

# 🧩 Learning Objectives

This project helps practice:

* Event handling
* Windows Forms UI
* Game state management
* Conditional logic
* LINQ usage
* Basic AI behavior

---

# 📄 License

This project is open-source and available under the MIT License.

---

# 👨‍💻 Author

Developed by **[Doğa Kartay]**
