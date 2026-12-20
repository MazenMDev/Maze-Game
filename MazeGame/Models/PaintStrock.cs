using System;
using System.Collections.Generic;

namespace MazeGame.Models {
    public sealed class PaintStroke {
        enum Action { Undecided, PlaceWall, RemoveWall, PlaceGoal, RemoveGoal, MoveStart, Erase }

        readonly GridModel model;
        readonly CellType tool;
        readonly HashSet<(int Row, int Col)> visited = new();
        Action action = Action.Undecided;
        double lastX;
        double lastY;

        public PaintStroke(GridModel model, CellType tool, double gridX, double gridY) {
            this.model = model;
            this.tool = tool;
            lastX = gridX;
            lastY = gridY;
        }

        public bool Begin() {
            return Visit((int)Math.Floor(lastY), (int)Math.Floor(lastX));
        }

        public bool MoveTo(double gridX, double gridY) {
            double x0 = lastX, y0 = lastY;
            lastX = gridX;
            lastY = gridY;

            int col = (int)Math.Floor(x0);
            int row = (int)Math.Floor(y0);
            int endCol = (int)Math.Floor(gridX);
            int endRow = (int)Math.Floor(gridY);

            bool changed = false;
            if (col == endCol && row == endRow) return Visit(row, col);

            double dx = gridX - x0;
            double dy = gridY - y0;
            int stepX = Math.Sign(dx);
            int stepY = Math.Sign(dy);
            double tDeltaX = dx != 0 ? Math.Abs(1.0 / dx) : double.PositiveInfinity;
            double tDeltaY = dy != 0 ? Math.Abs(1.0 / dy) : double.PositiveInfinity;
            double tMaxX = dx > 0 ? (col + 1 - x0) * tDeltaX
                         : dx < 0 ? (x0 - col) * tDeltaX
                         : double.PositiveInfinity;
            double tMaxY = dy > 0 ? (row + 1 - y0) * tDeltaY
                         : dy < 0 ? (y0 - row) * tDeltaY
                         : double.PositiveInfinity;

            changed |= Visit(row, col);
            int steps = Math.Abs(endCol - col) + Math.Abs(endRow - row);
            for (int i = 0; i < steps; i++) {
                if (tMaxX < tMaxY) {
                    col += stepX;
                    tMaxX += tDeltaX;
                }
                else {
                    row += stepY;
                    tMaxY += tDeltaY;
                }
                changed |= Visit(row, col);
            }
            return changed;
        }

        bool Visit(int row, int col) {
            if (!model.InBounds(row, col)) return false;

            if (tool == CellType.Start) {
                return model.SetStart(row, col);
            }

            if (!visited.Add((row, col))) return false;

            if (action == Action.Undecided) action = DecideAction(model.Cells[row, col]);

            return action switch {
                Action.PlaceWall => model.PlaceWall(row, col),
                Action.RemoveWall => model.RemoveWall(row, col),
                Action.PlaceGoal => model.PlaceGoal(row, col),
                Action.RemoveGoal => model.RemoveGoal(row, col),
                Action.Erase => model.Erase(row, col),
                _ => false
            };
        }

        Action DecideAction(CellType first) {
            return tool switch {
                CellType.Wall => first == CellType.Wall ? Action.RemoveWall : Action.PlaceWall,
                CellType.Goal => first == CellType.Goal ? Action.RemoveGoal : Action.PlaceGoal,
                CellType.Start => Action.MoveStart,
                _ => Action.Erase
            };
        }
    }
}
