# Gameplay systems in C#

Eight small examples for Unity developers. These are standalone teaching examples, written for this collection with Codex. They use plain C# so you can test a rule without loading a scene. They are not extracts from commercial projects.

## Run the checks

Install the .NET 10 SDK and run `dotnet run` from the repository root. [The test runner](Tests/Program.cs) stops at the first failed check. Expected output: **13 checks passed.**

| Example | How to use it | Boundary to test |
| --- | --- | --- |
| [Jump grace period](MovementSystem/Jump.cs) | Record the last grounded time. Consume it on jump and stop reporting grounded until takeoff. | A second press cannot reuse the same grace window. |
| [Round state and events](StateMachine/Round.cs) | Subscribe to Changed and advance from waiting to playing to finished. | Skipped phases emit no event. |
| [Object pool](ObjectPooling/Pool.cs) | Rent a reference, reset its state and return it. Use objects with stable reference equality. | Returning twice is an error. |
| [Shortest path](PuzzleSolver/Route.cs) | Supply a valid adjacency list with zero-based node IDs and equal edge costs. | Unreachable goals return -1. Time is O(V + E), space is O(V). |
| [Editor undo](LevelEditor/TileMap.cs) | Paint one cell per operation on a fixed grid. | Repainting an unchanged tile leaves history alone. |
| [Save migration](SaveSystem/Progress.cs) | Pass the old level order and completed indices before changing the campaign. | Ignore invalid indices and deduplicate IDs. |
| [Sound gate](AudioManager/SoundGate.cs) | Pass a frame number and cue name before playing audio. | The same cue can play again next frame. |
| [Snapshot ordering](Multiplayer/Snapshot.cs) | Use one instance per peer with increasing session ticks. | A delayed packet cannot rewind position. |

## Unity integration

Copy only the example you need into your project. Supply the clock, frame number, inputs and scene references from a MonoBehaviour. Keep the console runner outside Assets. The checks exercise the plain C# logic only. There are no Unity scenes or network transports in this repository.
