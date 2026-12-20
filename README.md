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
3. Pick a grid size from 5 to 30 with the **Size** stepper, then press **Create grid** (or **Reset grid** to clear the current one).
4. Pick a tool and draw on the board. Click-and-drag paints many cells at once:
   - **Obstacle** (`1`), **Start** (`2`), **Goal** (`3`, one or more), **Erase** (`4`)
   - Right-click erases with any tool selected.
5. Choose an algorithm and press **Run search** (or `Space`). While it plays, the same button (or `Space`, `Esc`) skips to the end.
6. **Clear result** removes the search colours and keeps the maze.

The **Speed** slider sets the time per explored node (500 ms to 4 ms) and can be changed while a search is playing. **Sound effects** can be turned off at any time.

## Board colours

The board uses the required colours exactly:

| Element | Colour |
| --- | --- |
| Start | `#1E6FD9` |
| Goal(s) | `#F2B705` |
| Obstacle | `#2B2B2B` |
| Explored | `#F28B82` |
| Frontier | `#FFD27A` |
| Final path | `#4CAF50` |

The start is drawn as a pawn and each goal as a queen. While a search plays, a rook moves over the board: it visits each node as it is expanded, then walks the final path to the goal.

## Path cost g(n) and heuristic h(n)

Every algorithm in `algorithms/search_algorithms.py` tracks both values for each node:

- **g(n)**: the path cost from the start, 1 per move (`step_cost`).
- **h(n)**: the Manhattan distance to the nearest goal (`heuristic`). It never overestimates on a 4-direction grid, so A* finds a shortest path.

| Algorithm | Frontier order |
| --- | --- |
| BFS | first in, first out |
| DFS | last in, first out |
| UCS | lowest g(n) |
| Greedy Best-First | lowest h(n) |
| A* | lowest f(n) = g(n) + h(n) |

The script reports g(n) and h(n) for every explored and frontier node (`explored_g`, `explored_h`, `frontier_added_g`, `frontier_added_h`). On the board, each reached cell shows g(n) in its top-left corner and h(n) in its bottom-right corner. For Greedy and A*, h(n) also appears on every unreached cell. The **Node** panel shows g(n), h(n) and f(n) for the node being expanded, or for the cell under the mouse, and highlights the value the selected algorithm orders by.

The Python algorithms are in `algorithms/search_algorithms.py`. The WinForms GUI communicates with that script through a temporary JSON file.