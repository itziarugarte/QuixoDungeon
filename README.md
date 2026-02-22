# ⚔️ Quixo Dungeon

> A dungeon-themed digital adaptation of the classic **Quixo** board game, built in Unity — featuring online multiplayer, intelligent AI opponents, and an immersive story mode.

<br>

## 📖 About

**Quixo Dungeon** reimagines the traditional Quixo strategy game within a dark, atmospheric dungeon setting. Players compete on a 5×5 grid, pushing tiles to form a complete row, column, or diagonal of their symbol. The game blends strategic depth with rich visual storytelling, dungeon ambiance, and a cast of fantastical characters.

### What is Quixo?

Quixo is a two-player abstract strategy game played on a 5×5 board of tiles. On each turn, a player selects a tile on the edge of the board that is either blank or displays their symbol, removes it, and pushes it back into the board from any side — sliding the remaining tiles accordingly. The first player to align five of their symbols in a row, column, or diagonal wins.

<br>

## ✨ Features

### 🎮 Game Modes

| Mode | Description |
|------|-------------|
| **Local Multiplayer** | Two players compete on the same device, taking turns on the shared board. |
| **Online Multiplayer** | Real-time matches over the internet via Photon PUN2. Create or join rooms from the lobby. |
| **vs AI** | Challenge an AI opponent at three difficulty levels — *Novice*, *Advanced*, and *Expert*. |
| **Story Mode** | A narrative-driven campaign spanning three dungeon levels with unique encounters. |

### 🧠 AI System

The AI is powered by a custom **Value Iteration** algorithm combined with **Alpha-Beta Pruning** for efficient decision-making:

- **Reward-based evaluation** — Scores board states using controlled rows/columns and near-win detection.
- **Move simulation** — Explores the full action space of legal tile pushes.
- **Three difficulty tiers** — Each level increases the depth and sophistication of the AI's lookahead.

### 🎭 Dungeon Immersion

- **Character selection** — Choose from a roster of unique dungeon-themed characters.
- **Trash talk system** — Your AI opponent taunts you with context-aware, medieval-flavored insults that evolve as the game progresses (early, mid, and late game phases).
- **Atmospheric visuals** — Dark stone textures, graveyard props, magic effects, tornadoes, lava shaders, and skull-themed sprites.
- **Immersive audio** — Dungeon BGM, horror ambient soundscapes, battle music, and layered sound effects.

<br>

## 🛠️ Tech Stack

| Technology | Purpose |
|---|---|
| **Unity 2022.3.18f1 LTS** | Game engine (2D template) |
| **C#** | Core gameplay scripting |
| **Photon PUN2** | Real-time online multiplayer networking |
| **TextMesh Pro** | High-quality UI text rendering |
| **Cinemachine** | Camera management |
| **Post Processing Stack v2** | Visual effects and atmosphere |
| **Unity Timeline** | Cutscene and animation sequencing |

<br>

## 🚀 Getting Started

### Prerequisites

- **Unity 2022.3.18f1** (LTS) — [Download here](https://unity.com/releases/editor/whats-new/2022.3.18)
- A **Photon PUN2** App ID (free tier available at [photonengine.com](https://www.photonengine.com/))

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/itziarugarte/QuixoDungeon.git
   ```

2. **Open in Unity**
   - Launch Unity Hub
   - Click **Open** → navigate to the cloned folder
   - Select Unity version **2022.3.18f1**

3. **Configure Photon**
   - Open `Assets/Photon/PhotonUnityNetworking/Resources/PhotonServerSettings.asset`
   - Enter your Photon App ID

4. **Play**
   - Open `Assets/Scenes/LogoIntro.unity`
   - Press **▶ Play** in the Unity Editor

<br>

## 📁 Project Structure

```
Assets/
├── Animations/          # Character and effect animations
├── Audio/               # BGM, ambient sounds, and SFX
├── Fonts/               # Custom typefaces
├── GUI_Parts/           # UI components and panels
├── Photon/              # Photon PUN2 networking package
├── Prefabs/             # Reusable game object prefabs
├── Scenes/              # All game scenes
│   ├── LogoIntro        # Splash screen
│   ├── MainScene        # Main menu
│   ├── Lobby            # Online multiplayer lobby
│   ├── GameScene         # Local multiplayer
│   ├── MultiplayerGameScene  # Online multiplayer
│   ├── AIGameScene*      # AI matches (Novice/Advanced/Expert)
│   ├── StoryMode*        # Story campaign (3 levels)
│   └── ...
├── Scripts/             # C# game logic
│   ├── GameManager.cs           # Local game flow
│   ├── MultiplayerGameManager.cs # Online game flow (Photon RPCs)
│   ├── AIGameManager.cs         # AI match management
│   ├── AIValueIteration.cs      # AI decision engine
│   ├── LobbyManager.cs          # Room creation and matchmaking
│   ├── TrashTalkerScript.cs     # AI trash talk dialogue
│   ├── SquareSelect.cs          # Tile interaction handler
│   └── ...
├── Sprites/             # Characters, backgrounds, creatures, cards
└── Videos/              # Intro cinematics
```

<br>

## 🎮 How to Play

1. **Select a tile** on the edge of the board that is either empty or shows your symbol.
2. **Choose a direction** to push the tile back into the board.
3. All tiles in that row or column **slide** to accommodate the move.
4. **Win** by aligning **five of your symbols** in a row, column, or diagonal.

<br>

## 👥 Team Six

| Contributor |
|---|
| **Ingalsabe** |
| **Itziar Ugarte** |
| **Joshua Sutton** |
| **Kate Guyer** |
| **Kyle Shanachilubwa** |

<br>

## 📄 License

This project was developed as an academic/team project. Please refer to the repository for specific licensing information.

---

<p align="center">
  <i>Built with 🎲 strategy and ⚔️ dungeon spirit by Team Six</i>
</p>
