import json
import sys
import time
from collections import deque
import heapq
import itertools


STEP_COST = 1


def step_cost(a, b):
    return STEP_COST


def heuristic(cell, goals):
    return min(abs(cell[0] - goal[0]) + abs(cell[1] - goal[1]) for goal in goals)


def get_neighbors(r, c, size, walls):
    result = []
    for dr, dc in [(-1, 0), (0, 1), (1, 0), (0, -1)]:
        nr, nc = r + dr, c + dc
        if 0 <= nr < size and 0 <= nc < size and (nr, nc) not in walls:
            result.append((nr, nc))
    return result


class SearchTrace:
    def __init__(self, goals):
        self.goals = goals
        self.explored = []
        self.explored_g = []
        self.explored_h = []
        self.frontier_added = []
        self.frontier_added_g = []
        self.frontier_added_h = []

    def expand(self, cell, g):
        self.explored.append(cell)
        self.explored_g.append(g)
        self.explored_h.append(heuristic(cell, self.goals))

    def add_frontier(self, added):
        self.frontier_added.append([cell for cell, _ in added])
        self.frontier_added_g.append([g for _, g in added])
        self.frontier_added_h.append([heuristic(cell, self.goals) for cell, _ in added])

    def result(self, path=None, goal=None, cost=0):
        return {
            "explored": self.explored,
            "explored_g": self.explored_g,
            "explored_h": self.explored_h,
            "frontier_added": self.frontier_added,
            "frontier_added_g": self.frontier_added_g,
            "frontier_added_h": self.frontier_added_h,
            "path": path or [],
            "goal_reached": goal,
            "path_cost": cost,
            "expanded": len(self.explored),
        }


def bfs(start, goals, size, walls):
    trace = SearchTrace(goals)
    queue = deque([(start, [start], 0)])
    visited = {start}

    while queue:
        cell, path, g = queue.popleft()
        trace.expand(cell, g)

        if cell in goals:
            trace.add_frontier([])
            return trace.result(path, cell, g)

        added = []
        for n in get_neighbors(cell[0], cell[1], size, walls):
            if n not in visited:
                visited.add(n)
                g_n = g + step_cost(cell, n)
                queue.append((n, path + [n], g_n))
                added.append((n, g_n))
        trace.add_frontier(added)

    return trace.result()


def dfs(start, goals, size, walls):
    trace = SearchTrace(goals)
    stack = [(start, [start], 0)]
    visited = {start}

    while stack:
        cell, path, g = stack.pop()
        trace.expand(cell, g)

        if cell in goals:
            trace.add_frontier([])
            return trace.result(path, cell, g)

        added = []
        for neighbor in reversed(get_neighbors(cell[0], cell[1], size, walls)):
            if neighbor not in visited:
                visited.add(neighbor)
                g_n = g + step_cost(cell, neighbor)
                stack.append((neighbor, path + [neighbor], g_n))
                added.append((neighbor, g_n))
        trace.add_frontier(added)

    return trace.result()


def ucs(start, goals, size, walls):
    trace = SearchTrace(goals)
    counter = itertools.count()
    queue = [(0, next(counter), start, [start])]
    best_g = {start: 0}

    while queue:
        g, _, cell, path = heapq.heappop(queue)
        if g != best_g.get(cell):
            continue

        trace.expand(cell, g)

        if cell in goals:
            trace.add_frontier([])
            return trace.result(path, cell, g)

        added = []
        for neighbor in get_neighbors(cell[0], cell[1], size, walls):
            g_n = g + step_cost(cell, neighbor)
            if g_n < best_g.get(neighbor, float("inf")):
                best_g[neighbor] = g_n
                heapq.heappush(queue, (g_n, next(counter), neighbor, path + [neighbor]))
                added.append((neighbor, g_n))
        trace.add_frontier(added)

    return trace.result()


def greedy_best_first(start, goals, size, walls):
    trace = SearchTrace(goals)
    counter = itertools.count()
    queue = [(heuristic(start, goals), next(counter), start, [start], 0)]
    visited = {start}

    while queue:
        _, _, cell, path, g = heapq.heappop(queue)
        trace.expand(cell, g)

        if cell in goals:
            trace.add_frontier([])
            return trace.result(path, cell, g)

        added = []
        for neighbor in get_neighbors(cell[0], cell[1], size, walls):
            if neighbor not in visited:
                visited.add(neighbor)
                g_n = g + step_cost(cell, neighbor)
                h_n = heuristic(neighbor, goals)
                heapq.heappush(queue, (h_n, next(counter), neighbor, path + [neighbor], g_n))
                added.append((neighbor, g_n))
        trace.add_frontier(added)

    return trace.result()


def astar(start, goals, size, walls):
    trace = SearchTrace(goals)
    counter = itertools.count()
    queue = [(0 + heuristic(start, goals), 0, next(counter), start, [start])]
    best_g = {start: 0}

    while queue:
        _, g, _, cell, path = heapq.heappop(queue)
        if g != best_g.get(cell):
            continue

        trace.expand(cell, g)

        if cell in goals:
            trace.add_frontier([])
            return trace.result(path, cell, g)

        added = []
        for neighbor in get_neighbors(cell[0], cell[1], size, walls):
            g_n = g + step_cost(cell, neighbor)
            if g_n < best_g.get(neighbor, float("inf")):
                best_g[neighbor] = g_n
                f_n = g_n + heuristic(neighbor, goals)
                heapq.heappush(queue, (f_n, g_n, next(counter), neighbor, path + [neighbor]))
                added.append((neighbor, g_n))
        trace.add_frontier(added)

    return trace.result()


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
