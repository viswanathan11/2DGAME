# 2D Platformer Game

This repository contains the source code for a 2D platformer game developed in Unity. The game features a player character who can run, jump, and attack enemies. The goal is to navigate through the level, collect coins, and defeat enemies to reach the end.

## Getting Started

To get started with this project, you'll need to have Unity Hub and a compatible version of the Unity Editor installed.

### Prerequisites

*   **Unity Hub**: [Download Unity Hub](https://unity.com/download)
*   **Unity Editor**: This project was created with Unity 2022.3.10f1. You can install it through Unity Hub.

### Installation

1.  **Clone the repository**:
    ```bash
    git clone https://github.com/your-username/your-repository.git
    ```
2.  **Open the project in Unity Hub**:
    *   Launch Unity Hub.
    *   Click the "Open" button.
    *   Navigate to the cloned repository's root folder and select it.
    *   The project will now open in the Unity Editor.

## Gameplay

The player controls a character who can perform the following actions:

*   **Movement**: Use the A/D keys or the left/right arrow keys to move left and right.
*   **Jumping**: Press the spacebar, W key, or up arrow key to jump.
*   **Attacking**: Click the left mouse button or press the F key to attack.
*   **Rolling**: Press the S key or down arrow key to roll.

The objective is to collect coins, defeat enemies, and reach the key at the end of the level to win.

## Scripts Overview

The core gameplay logic is handled by a set of C# scripts located in the `Assets/Script` directory.

*   `player.cs`: Manages the player's movement, attacks, health, and interactions with the game world.
*   `enemyknight.cs`: Defines the behavior of the knight enemy, including its movement, attack, and health.
*   `enemy2.cs`: Defines the behavior of a second enemy type.
*   `samurai.cs`: Defines the behavior of the samurai enemy.
*   `GameOverui.cs`: Manages the game over UI, providing options to return to the main menu or retry the level.
*   `scenemanagment.cs`: Handles scene transitions, such as starting the game, quitting, and returning to the menu.
*   `sound.cs`: Manages the game's sound effects and background music.
