namespace MazeGame.Audio
{
    public enum CueKind { NodeExplored, GoalReached }

    public sealed class SoundCues
    {
        readonly record struct Pending(CueKind Kind, int Run, long Version, double RaisedAt, double Progress);

        readonly List<Pending> pending = new();
        int currentRun = -1;
        int goalPlayedRun = -1;
        double lastExploreAt = double.NegativeInfinity;

        public SoundCues(SoundBank? bank, ISoundOutput? output)
        {
            Bank = bank;
            Output = output;
        }

        public SoundBank? Bank { get; set; }
        public ISoundOutput? Output { get; set; }
        public bool Enabled { get; set; } = true;
        public double MinExploreIntervalMs { get; set; } = 45;

        public double MaxExploreDelayMs { get; set; } = 200;

        public Action<string>? Trace { get; set; }

        public int PendingCount => pending.Count;

        public void BeginRun(int run)
        {
            pending.Clear();
            currentRun = run;
            lastExploreAt = double.NegativeInfinity;
            Output?.StopAll();
        }

        public void Cancel()
        {
            pending.Clear();
            currentRun = -1;
            Output?.StopAll();
        }

        public void Raise(CueKind kind, int run, long version, double now, double progress = 0)
        {
            if (run != currentRun) return;
            if (kind == CueKind.GoalReached && goalPlayedRun == run) return;
            pending.Add(new Pending(kind, run, version, now, progress));
        }

        public void Present(long presentedVersion, double now)
        {
            if (pending.Count == 0) return;

            bool goal = false;
            bool explore = false;
            double exploreProgress = 0;
            long exploreVersion = 0;

            for (int i = 0; i < pending.Count; i++)
            {
                var p = pending[i];
                if (p.Run != currentRun) { pending.RemoveAt(i--); continue; }
                if (p.Version > presentedVersion) continue;
                pending.RemoveAt(i--);

                if (p.Kind == CueKind.GoalReached)
                {
                    if (goalPlayedRun != p.Run) goal = true;
                }
                else if (now - p.RaisedAt <= MaxExploreDelayMs)
                {
                    explore = true;
                    if (p.Progress >= exploreProgress) { exploreProgress = p.Progress; exploreVersion = p.Version; }
                }
            }

            if (goal)
            {
                goalPlayedRun = currentRun;
                if (Enabled && Bank != null && Output != null) Output.Play(Bank.Goal);
                Trace?.Invoke($"goal run={currentRun} version={presentedVersion} at={now:0.0}");
                return;
            }

            if (explore && now - lastExploreAt >= MinExploreIntervalMs)
            {
                lastExploreAt = now;
                if (Enabled && Bank != null && Output != null) Output.Play(Bank.ExploreFor(exploreProgress));
                Trace?.Invoke($"explore run={currentRun} version={exploreVersion} presented={presentedVersion} at={now:0.0}");
            }
        }
    }
}
