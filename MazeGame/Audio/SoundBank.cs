using System.Runtime.InteropServices;

namespace MazeGame.Audio
{
    public sealed class SoundClip : IDisposable
    {
        public SoundClip(string name, short[] samples, int sampleRate)
        {
            Name = name;
            Samples = samples;
            SampleRate = sampleRate;
            ByteLength = samples.Length * sizeof(short);
            Pointer = Marshal.AllocHGlobal(ByteLength);
            Marshal.Copy(samples, 0, Pointer, samples.Length);
        }

        public string Name { get; }
        public short[] Samples { get; }
        public int SampleRate { get; }
        public int ByteLength { get; }
        public IntPtr Pointer { get; private set; }
        public double DurationMs => Samples.Length * 1000.0 / SampleRate;

        public void Dispose()
        {
            if (Pointer == IntPtr.Zero) return;
            Marshal.FreeHGlobal(Pointer);
            Pointer = IntPtr.Zero;
        }
    }

    public sealed class SoundBank : IDisposable
    {
        public const int SampleRate = 44100;
        const double ExplorePeak = 0.13;
        const double GoalPeak = 0.32;

        static readonly double[] ExploreNotes = { 587.33, 659.26, 783.99, 880.00, 987.77, 1174.66 };

        SoundBank(SoundClip[] explore, SoundClip goal)
        {
            Explore = explore;
            Goal = goal;
        }

        public IReadOnlyList<SoundClip> Explore { get; }
        public SoundClip Goal { get; }

        public SoundClip ExploreFor(double progress)
        {
            int i = (int)Math.Floor(Math.Clamp(progress, 0, 1) * Explore.Count);
            return Explore[Math.Min(i, Explore.Count - 1)];
        }

        public static SoundBank Create()
        {
            var explore = ExploreNotes.Select((f, i) => new SoundClip("explore-" + i, Normalize(Tock(f), ExplorePeak), SampleRate)).ToArray();
            var goal = new SoundClip("goal", Normalize(Chime(), GoalPeak), SampleRate);
            return new SoundBank(explore, goal);
        }

        static double[] Tock(double freq)
        {
            int n = (int)(SampleRate * 0.16);
            var s = new double[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SampleRate;
                double attack = 1 - Math.Exp(-t / 0.0012);
                double body = Math.Sin(2 * Math.PI * freq * t) * Math.Exp(-t / 0.045);
                double knock = 0.30 * Math.Sin(2 * Math.PI * freq * 3.98 * t) * Math.Exp(-t / 0.010);
                double air = 0.06 * Math.Sin(2 * Math.PI * freq * 2 * t) * Math.Exp(-t / 0.030);
                s[i] = attack * (body + knock + air);
            }
            FadeOut(s, 0.012);
            return s;
        }

        static double[] Chime()
        {
            int n = (int)(SampleRate * 1.45);
            var s = new double[n];
            AddBell(s, 783.99, 0.000, 0.30, 0.80);
            AddBell(s, 987.77, 0.085, 0.30, 0.80);
            AddBell(s, 1174.66, 0.170, 0.34, 0.85);
            AddBell(s, 1567.98, 0.255, 0.62, 1.00);
            AddSine(s, 392.00, 0.255, 0.55, 0.30);
            FadeOut(s, 0.04);
            return s;
        }

        static void AddBell(double[] s, double freq, double startSec, double decaySec, double gain)
        {
            (double ratio, double amp, double decayScale)[] partials =
            {
                (1.0, 1.0, 1.0), (2.0, 0.32, 0.6), (3.0, 0.12, 0.4), (4.16, 0.05, 0.25),
            };
            int start = (int)(startSec * SampleRate);
            for (int i = start; i < s.Length; i++)
            {
                double t = (double)(i - start) / SampleRate;
                double attack = 1 - Math.Exp(-t / 0.003);
                double v = 0;
                foreach (var (ratio, amp, decayScale) in partials)
                    v += amp * Math.Sin(2 * Math.PI * freq * ratio * t) * Math.Exp(-t / (decaySec * decayScale));
                s[i] += gain * attack * v;
            }
        }

        static void AddSine(double[] s, double freq, double startSec, double decaySec, double gain)
        {
            int start = (int)(startSec * SampleRate);
            for (int i = start; i < s.Length; i++)
            {
                double t = (double)(i - start) / SampleRate;
                double attack = 1 - Math.Exp(-t / 0.02);
                s[i] += gain * attack * Math.Sin(2 * Math.PI * freq * t) * Math.Exp(-t / decaySec);
            }
        }

        static void FadeOut(double[] s, double seconds)
        {
            int n = Math.Min(s.Length, (int)(seconds * SampleRate));
            for (int i = 0; i < n; i++)
                s[s.Length - 1 - i] *= (double)i / n;
        }

        static short[] Normalize(double[] s, double peak)
        {
            double max = s.Max(v => Math.Abs(v));
            double scale = max > 0 ? peak / max : 0;
            return s.Select(v => (short)Math.Round(Math.Clamp(v * scale, -1, 1) * short.MaxValue)).ToArray();
        }

        public void Dispose()
        {
            foreach (var clip in Explore) clip.Dispose();
            Goal.Dispose();
        }
    }
}
