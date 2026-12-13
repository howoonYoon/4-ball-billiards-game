# 🎱 4-Ball Billiards Game

**A Unity 4-ball billiards game where you strike the ball with a real cue on an Arduino pressure sensor**

Aim the ball with the mouse, then press a cue stick against a **force-sensitive resistor (FSR)** to set how hard you hit it.
This is a two-player game. Scores appear on an **LCD** connected to the Arduino, and a **piezo buzzer** beeps when a player scores.

> Robotics course team project · Team 10
>
> 📦 This is an undergraduate project from **2019**. It was uploaded to GitHub later as an archive, so the commit dates do not match when the project was made.

▶️ **Demo video:** https://youtu.be/B1lCNcWxwvM

[![Demo video](https://img.youtube.com/vi/B1lCNcWxwvM/hqdefault.jpg)](https://youtu.be/B1lCNcWxwvM)

---

## Game Rules

- Two players take turns, one playing the **white ball** and the other the **yellow ball**.
- You score by hitting **both red balls** with your own ball. Each score is worth **10 points**.
- Hitting only one red ball, or **hitting your opponent's ball**, does not score.
- After you score, you get **one more shot**.
- The first player to reach **50 points** wins. The LCD shows the winner and the buzzer plays a melody.

## Controls

1. **Move the mouse** to aim the ball. An aiming line shows the direction on screen.
2. **Press the pressure sensor with the cue stick.** The harder you press, the harder the ball is hit (power 5–95).
3. **Press the push button** to reset the scores.

## System Architecture

```
┌──────────────────────┐        Serial (115200 baud)       ┌──────────────────────┐
│       Arduino        │  ───── pressure value (5–95) ────▶ │        Unity         │
│                      │                                    │                      │
│  FSR sensor (A0)     │  ◀──── score signal 'W' / 'Y' ──── │  Ball physics        │
│  16x2 LCD            │                                    │  Collision checks    │
│  Piezo buzzer (D13)  │                                    │  Mouse aiming        │
│  Push button (D8)    │                                    │  Turn handling       │
└──────────────────────┘                                    └──────────────────────┘
```

- **Arduino → Unity:** The Arduino maps the FSR reading to a range of 5–95 with `map()` and sends it with `Serial.println()`.
- **Unity → Arduino:** When a player scores, Unity sends `'W'` (white ball) or `'Y'` (yellow ball) with `SerialPort.WriteLine()`. The Arduino then adds the points and sounds the buzzer.

### Hardware

| Component | Pin | Purpose |
|---|---|---|
| FSR pressure sensor | A0 | Shot power input |
| 16x2 LCD | D2–D7 | Shows white/yellow scores and the winner |
| Piezo buzzer | D13 | Score beep and victory melody |
| Push button | D8 | Score reset |

## Project Structure

```
robotics_project_Aduino/
├── robotics_project_Aduino/
│   ├── robotics_project.ino   # Arduino: sensor input, LCD scoreboard, buzzer
│   └── pitches.h              # Note frequencies for the buzzer
└── UnityScript/
    ├── whiteball.cs           # White ball: serial input, movement, collision and scoring
    ├── yellowball.cs          # Yellow ball: same as above
    ├── Line.cs                # Mouse aiming line (LineRenderer)
    └── Turn.cs                # Current turn (false = white, true = yellow)
```

## Getting Started

### 1. Arduino

1. Wire the components as shown in the hardware table.
2. Open `robotics_project.ino` in the Arduino IDE and upload it. The sketch uses the `LiquidCrystal` library.

### 2. Unity

1. Create a new 3D project and copy the scripts in `UnityScript/` into `Assets/`.
2. Set **Player Settings → Api Compatibility Level** to `.NET Framework` (or `.NET 4.x`). `System.IO.Ports` needs this setting.
3. Set up the scene:
   - `whiteball` and `yellowball` objects: add a `Rigidbody` and a Collider, attach the matching script, and tag them `whiteball` and `yellowball`.
   - Two red balls: tag them `redball1` and `redball2`.
   - An empty object named `GameObject` with `Turn.cs` attached.
   - An aiming-line object with a `LineRenderer` and `Line.cs` attached.
   - A Physic Material (bounciness, drag, and so on) on the balls and cushions so they move like billiard balls.
4. Change the serial port in the scripts (`"COM4"`) to the port your Arduino is connected to.
5. Close the Arduino IDE's Serial Monitor before you press Play in Unity, because only one program can use the port at a time.

> After each shot, the game waits **15 seconds**, then checks whether the shot scored and switches turns.

## Tech Stack

- **Unity** (C#): Rigidbody physics, collision detection, LineRenderer
- **Arduino** (C++): LiquidCrystal, analogRead, tone
- **Serial communication**: `System.IO.Ports.SerialPort` ↔ Arduino `Serial`
