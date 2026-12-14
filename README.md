# Maze Search Game

## Option and algorithms

This project implements **Option A: Maze** with exactly five search algorithms:

- Uninformed: Breadth-First Search (BFS), Depth-First Search (DFS), Uniform-Cost Search (UCS)
- Informed: Greedy Best-First Search, A*

The maze uses 4-direction movement in Up, Right, Down, Left order. The start and goals cannot be placed on walls.

## Run

1. Install Python 3 and the .NET 10 SDK on Windows.
2. Open `MazeGame.slnx` in Visual Studio or run:
   ```powershell
   dotnet build MazeGame.slnx
   dotnet run --project MazeGame/MazeGame.csproj
   ```
3. Enter a grid size from 5 to 30 and create the grid.
4. Use the paint controls to add walls, the start, and one or more goals.
5. Choose an algorithm and press **Run**. Use **Clear Path** to keep the maze setup or **Reset** to clear it.

The Python algorithms are in `algorithms/search_algorithms.py`. The WinForms GUI communicates with that script through a temporary JSON file.