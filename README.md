# Prototype 1 — Driving Simulator

A 3D driving prototype built with **Unity and C#** as part of the Unity Learn **Junior Programmer / Create with Code** course (Unit 1 — Player Control).

Drive a vehicle down a road, steer around obstacles, and get a feel for basic player control in Unity.
![Gameplay](screenshots/gameplay-driving-simulator.jpg)

## How to play

- **↑ / W** — accelerate forward
- **↓ / S** — reverse
- **← → / A D** — steer left and right
- Avoid the obstacles on the road — or hit them and see what happens.

## What I built

- `PlayerController.cs` — reads keyboard input (`Input.GetAxis`) and moves/rotates the vehicle with `Transform.Translate` and `Transform.Rotate`, using `Time.deltaTime` for frame-rate-independent movement.
- `FollowPlayer.cs` — a camera script that follows the vehicle down the road, keeping it in view.
- Vehicle and obstacle setup in the Unity Editor, with colliders so the vehicle interacts with obstacles instead of passing through them.
- Tunable `speed` and `turnSpeed` values in the Inspector to adjust how the car feels.

## What I learned

- Moving GameObjects with code: `Transform`, vectors, and `Time.deltaTime`.
- Reading player input with `Input.GetAxis("Horizontal")` / `Input.GetAxis("Vertical")`.
- Variables, methods, and `Update()` — the core loop of a Unity script.
- Setting up a camera, colliders, and a basic 3D scene in the Unity Editor.
- Writing a small test script to check the prototype's features, as a QA pass.

## How to run

1. Clone this repository.
2. Open the project in **Unity Hub** with the Unity version used in the course.
3. Open the `Prototype 1` scene in `Assets/Scenes`.
4. Press **Play** and drive with the arrow keys.

## Tech

- Unity (3D)
- C#
- Unity Learn — Junior Programmer pathway, Create with Code, Unit 1

## Author

**Diego Lança** — Game Programmer | Unity & C# Developer
- GitHub: [github.com/diego-lanca](https://github.com/diego-lanca)
- LinkedIn: [linkedin.com/in/diego-lanca-oliveira](https://www.linkedin.com/in/diego-lanca-oliveira)
