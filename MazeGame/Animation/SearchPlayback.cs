using MazeGame.Bridge;

namespace MazeGame.Animation
{
    public enum PlaybackEventKind { NodeExplored, PathStep, GoalReached, Finished }

    public readonly record struct PlaybackEvent(PlaybackEventKind Kind, int Index, int Row, int Col);

    public sealed class SearchPlayback
    {
        readonly SearchResult result;
        double accumulator;
        double lastStepMs = -1;
        bool pausePassed;

        public SearchPlayback(SearchResult result)
        {
            this.result = result;
        }

        public SearchResult Result => result;
        public int ExploredShown { get; private set; }
        public int PathShown { get; private set; }
        public bool GoalReached { get; private set; }
        public bool IsFinished { get; private set; }
        public int ExploredTotal => result.Explored.Count;
        public int PathTotal => result.Path.Count;
        public bool IsTracingPath => ExploredShown >= ExploredTotal && PathShown > 0 && !IsFinished;

        public double StepProgress => lastStepMs > 0 ? Math.Clamp(accumulator / lastStepMs, 0, 1) : 0;

        public (double Row, double Col)? PiecePosition()
        {
            if (ExploredShown == 0) return null;
            if (IsFinished)
            {
                var end = PathTotal > 0 ? result.Path[PathTotal - 1] : result.Explored[ExploredShown - 1];
                return (end[0], end[1]);
            }

            double t = StepProgress;
            int[] from, to;
            double move;
            if (ExploredShown < ExploredTotal)
            {
                from = result.Explored[ExploredShown - 1];
                to = result.Explored[ExploredShown];
                move = SmoothStep(AfterHold(t, 0.4));
            }
            else if (!pausePassed)
            {
                from = result.Explored[ExploredTotal - 1];
                to = result.Path[0];
                move = SmoothStep(AfterHold(t, 0.25));
            }
            else if (PathShown == 0)
            {
                return (result.Path[0][0], result.Path[0][1]);
            }
            else
            {
                from = result.Path[PathShown - 1];
                to = result.Path[PathShown];
                move = t;
            }
            return (from[0] + (to[0] - from[0]) * move, from[1] + (to[1] - from[1]) * move);
        }

        static double AfterHold(double t, double hold) => Math.Clamp((t - hold) / (1 - hold), 0, 1);
        static double SmoothStep(double x) => x * x * (3 - 2 * x);

        public static double PathStepMs(double exploreStepMs) => Math.Clamp(exploreStepMs * 0.5, 8, 150);

        public static double PauseMs(double exploreStepMs) => Math.Clamp(exploreStepMs * 2, 120, 400);

        double CurrentStepMs(double exploreStepMs)
        {
            if (ExploredShown < ExploredTotal) return exploreStepMs;
            if (!pausePassed) return PauseMs(exploreStepMs);
            return PathStepMs(exploreStepMs);
        }

        public void Advance(double elapsedMs, double exploreStepMs, List<PlaybackEvent> output)
        {
            if (IsFinished) return;
            exploreStepMs = Math.Max(1, exploreStepMs);

            double step = CurrentStepMs(exploreStepMs);
            if (lastStepMs < 0)
            {
                accumulator = step;
            }
            else if (Math.Abs(step - lastStepMs) > 1e-9)
            {
                accumulator *= step / lastStepMs;
            }

            accumulator += Math.Max(0, elapsedMs);
            while (!IsFinished)
            {
                step = CurrentStepMs(exploreStepMs);
                if (accumulator < step) break;
                accumulator -= step;
                EmitNext(output);
            }
            lastStepMs = CurrentStepMs(exploreStepMs);
        }

        public void SkipToEnd(List<PlaybackEvent> output)
        {
            while (!IsFinished) EmitNext(output);
        }

        void EmitNext(List<PlaybackEvent> output)
        {
            if (ExploredShown < ExploredTotal)
            {
                var c = result.Explored[ExploredShown];
                output.Add(new PlaybackEvent(PlaybackEventKind.NodeExplored, ExploredShown, c[0], c[1]));
                ExploredShown++;
                if (ExploredShown == ExploredTotal && PathTotal == 0) Finish(output);
                return;
            }

            if (PathTotal == 0)
            {
                Finish(output);
                return;
            }

            if (!pausePassed)
            {
                pausePassed = true;
                return;
            }

            var p = result.Path[PathShown];
            output.Add(new PlaybackEvent(PlaybackEventKind.PathStep, PathShown, p[0], p[1]));
            PathShown++;
            if (PathShown == PathTotal)
            {
                GoalReached = true;
                output.Add(new PlaybackEvent(PlaybackEventKind.GoalReached, PathShown - 1, p[0], p[1]));
                Finish(output);
            }
        }

        void Finish(List<PlaybackEvent> output)
        {
            if (IsFinished) return;
            IsFinished = true;
            output.Add(new PlaybackEvent(PlaybackEventKind.Finished, -1, -1, -1));
        }
    }
}
