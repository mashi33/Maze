# 3D Maze Game with Local Leaderboard

A minimalist 3D maze adventure game built in **Unity**, featuring a glassmorphic UI Toolkit interface and a secure, database-free local leaderboard system.

---

## 🚀 Features

* **Glassmorphic UI Design:** Modern frosted-glass user interface crafted using Unity UI Toolkit (UXML and USS).
* **Local Leaderboard System:** Automatically tracks, sorts, and stores the Top 5 fastest completion times using `PlayerPrefs` without requiring an external database.
* **Nickname Validation:** Interactive start screen with input verification to ensure players enter a valid nickname before beginning the game.
* **Responsive Game States:** Smooth transitions between the Main Menu, Gameplay, and Victory/Leaderboard screens.

---

## 🛠️ Built With

* **Engine:** Unity (3D)
* **UI Framework:** Unity UI Toolkit (UXML, USS)
* **Scripting Language:** C#
* **Storage:** Unity `PlayerPrefs`

---

## 📂 Project Architecture

* `Assets/Scripts/`: Contains core game logic scripts including `GameWinManager.cs`, `MainMenuManager.cs`, and `LocalLeaderboard.cs`.
* `Assets/UIcodes/`: Houses UI stylesheets (`.uss`) and layout structures (`.uxml`) for menus and victory screens.
* `ProjectSettings/`: Essential Unity project configuration files.

---

## 🕹️ How to Play

1. Clone or download this repository.
2. Open the project using **Unity Hub** (Recommended Unity version: 2022 LTS or newer).
3. Open the main game scene and press **Play**.
4. Enter your nickname on the start screen and click **Start Game**.
5. Navigate through the 3D maze to the finish line as fast as you can to record your time on the Top 5 Leaderboard!

---

## 📄 License

This project is open-source and available for educational and portfolio purposes.