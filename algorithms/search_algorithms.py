import json
import sys
import time
from collections import deque
import heapq
import itertools


def get_neighbors(r, c, size, walls):
    result = []
    for dr, dc in [(-1, 0), (0, 1), (1, 0), (0, -1)]:
        nr, nc = r + dr, c + dc
        if 0 <= nr < size and 0 <= nc < size and (nr, nc) not in walls:
            result.append((nr, nc))
    return result


def bfs(start, goals, size, walls):
    queue = deque([(start, [start])])
    visited = {start}
    explored = []
    frontier_added = []

    while queue:
        cell, path = queue.popleft()
        explored.append(cell)

        if cell in goals:
            frontier_added.append([])
            return {
                "explored": explored,
                "frontier_added": frontier_added,
                "path": path,
                "goal_reached": cell,
                "path_cost": len(path) - 1,
                "expanded": len(explored),
            }

        added = []
        for n in get_neighbors(cell[0], cell[1], size, walls):
            if n not in visited:
                visited.add(n)
                queue.append((n, path + [n]))
                added.append(n)
        frontier_added.append(added)
  
    return {
        "explored": explored,
        "frontier_added": frontier_added,
        "path": [],
        "goal_reached": None,
        "path_cost": 0, 
        "expanded": len(explored),
    }


def dfs(start, goals, size, walls):
    stack = [(start, [start])]
    visited = {start}
    explored = []
    frontier_added = []

    while stack:
        cell, path = stack.pop()
        explored.append(cell)

        if cell in goals:
            frontier_added.append([])
            return {
                "explored": explored,
                "frontier_added": frontier_added,
                "path": path,
                "goal_reached": cell,
                "path_cost": len(path) - 1,
                "expanded": len(explored),
            }

        added = []
        for neighbor in reversed(get_neighbors(cell[0], cell[1], size, walls)):
            if neighbor not in visited:
                visited.add(neighbor)
                stack.append((neighbor, path + [neighbor]))
                added.append(neighbor)
        frontier_added.append(added)

    return {
        "explored": explored,
        "frontier_added": frontier_added,
        "path": [],
        "goal_reached": None,
        "path_cost": 0,
        "expanded": len(explored),
    }


def ucs(start, goals, size, walls):
    counter = itertools.count()
    queue = [(0, next(counter), start, [start])]
    best_cost = {start: 0}
    explored = []
    frontier_added = []

    while queue:
        cost, _, cell, path = heapq.heappop(queue)
        if cost != best_cost.get(cell):
            continue

        explored.append(cell)

        if cell in goals:
            frontier_added.append([])
            return {
                "explored": explored,
                "frontier_added": frontier_added,
                "path": path,
                "goal_reached": cell,
                "path_cost": cost,
                "expanded": len(explored),
            }

        added = []
        for neighbor in get_neighbors(cell[0], cell[1], size, walls):
            next_cost = cost + 1
            if next_cost < best_cost.get(neighbor, float("inf")):
                best_cost[neighbor] = next_cost
                heapq.heappush(
                    queue,
                    (next_cost, next(counter), neighbor, path + [neighbor]),
                )
                added.append(neighbor)
        frontier_added.append(added)

    return {
        "explored": explored,
        "frontier_added": frontier_added,
        "path": [],
        "goal_reached": None,
        "path_cost": 0,
        "expanded": len(explored),
    }


def manhattan(cell, goals):
    return min(abs(cell[0] - goal[0]) + abs(cell[1] - goal[1]) for goal in goals)


def greedy_best_first(start, goals, size, walls):
    counter = itertools.count()
    queue = [(manhattan(start, goals), next(counter), start, [start])]
    visited = {start}
    explored = []
    frontier_added = []

    while queue:
        _, _, cell, path = heapq.heappop(queue)
        explored.append(cell)

        if cell in goals:
            frontier_added.append([])
            return {
                "explored": explored,
                "frontier_added": frontier_added,
                "path": path,
                "goal_reached": cell,
                "path_cost": len(path) - 1,
                "expanded": len(explored),
            }

        added = []
        for neighbor in get_neighbors(cell[0], cell[1], size, walls):
            if neighbor not in visited:
                visited.add(neighbor)
                heapq.heappush(
                    queue,
                    (manhattan(neighbor, goals), next(counter), neighbor, path + [neighbor]),
                )
                added.append(neighbor)
        frontier_added.append(added)

    return {
        "explored": explored,
        "frontier_added": frontier_added,
        "path": [],
        "goal_reached": None,
        "path_cost": 0,
        "expanded": len(explored),
    }


def astar(start, goals, size, walls):
    counter = itertools.count()
    start_h = manhattan(start, goals)
    queue = [(start_h, 0, next(counter), start, [start])]
    best_cost = {start: 0}
    explored = []
    frontier_added = []

    while queue:
        _, cost, _, cell, path = heapq.heappop(queue)
        if cost != best_cost.get(cell):
            continue

        explored.append(cell)

        if cell in goals:
            frontier_added.append([])
            return {
                "explored": explored,
                "frontier_added": frontier_added,
                "path": path,
                "goal_reached": cell,
                "path_cost": cost,
                "expanded": len(explored),
            }

        added = []
        for neighbor in get_neighbors(cell[0], cell[1], size, walls):
            next_cost = cost + 1
            if next_cost < best_cost.get(neighbor, float("inf")):
                best_cost[neighbor] = next_cost
                priority = next_cost + manhattan(neighbor, goals)
                heapq.heappush(
                    queue,
                    (priority, next_cost, next(counter), neighbor, path + [neighbor]),
                )
                added.append(neighbor)
        frontier_added.append(added)

    return {
        "explored": explored,
        "frontier_added": frontier_added,
        "path": [],
        "goal_reached": None,
        "path_cost": 0,
        "expanded": len(explored),
    }


def main():
    with open(sys.argv[1]) as f:
        data = json.load(f)

    size = data["size"]
    walls = {tuple(w) for w in data["walls"]}
    start = tuple(data["start"])
    goals = [tuple(g) for g in data["goals"]]
    algorithm = data.get("algorithm", "BFS").lower()

    t0 = time.perf_counter()
    if algorithm == "dfs":
        result = dfs(start, goals, size, walls)
    elif algorithm == "ucs":
        result = ucs(start, goals, size, walls)
    elif algorithm == "greedy best-first":
        result = greedy_best_first(start, goals, size, walls)
    elif algorithm == "a*":
        result = astar(start, goals, size, walls)
    else:
        result = bfs(start, goals, size, walls)
    if algorithm == "greedy best-first":
        result["algorithm"] = "Greedy Best-First"
    else:
        result["algorithm"] = algorithm.upper() if algorithm != "a*" else "A*"
    result["time_ms"] = round((time.perf_counter() - t0) * 1000, 3)

    print(json.dumps(result))


if __name__ == "__main__":
    main()