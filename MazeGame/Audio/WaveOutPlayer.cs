using System.Runtime.InteropServices;

namespace MazeGame.Audio
{
    public interface ISoundOutput
    {
        void Play(SoundClip clip);
        void StopAll();
    }

    public sealed class WaveOutPlayer : ISoundOutput, IDisposable
    {
        const uint WaveMapper = unchecked((uint)-1);
        const int WaveFormatPcm = 1;
        const int WhdrDone = 0x1;

        [StructLayout(LayoutKind.Sequential)]
        struct WaveFormat
        {
            public ushort FormatTag;
            public ushort Channels;
            public uint SamplesPerSec;
            public uint AvgBytesPerSec;
            public ushort BlockAlign;
            public ushort BitsPerSample;
            public ushort Size;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct WaveHeader
        {
            public IntPtr Data;
            public uint BufferLength;
            public uint BytesRecorded;
            public IntPtr User;
            public uint Flags;
            public uint Loops;
            public IntPtr Next;
            public IntPtr Reserved;
        }

        [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr handle, uint deviceId, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr handle);
        [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr handle);

        static readonly int HeaderSize = Marshal.SizeOf<WaveHeader>();
        static readonly int FlagsOffset = (int)Marshal.OffsetOf<WaveHeader>(nameof(WaveHeader.Flags));

        sealed class Voice
        {
            public IntPtr Handle;
            public IntPtr Header;
            public bool Prepared;
            public long Sequence;
        }

        readonly List<Voice> voices = new();
        long sequence;
        bool disposed;

        public WaveOutPlayer(int sampleRate, int voiceCount = 6)
        {
            var format = new WaveFormat
            {
                FormatTag = WaveFormatPcm,
                Channels = 1,
                SamplesPerSec = (uint)sampleRate,
                BitsPerSample = 16,
                BlockAlign = 2,
                AvgBytesPerSec = (uint)(sampleRate * 2),
            };

            try
            {
                for (int i = 0; i < voiceCount; i++)
                {
                    if (waveOutOpen(out IntPtr handle, WaveMapper, ref format, IntPtr.Zero, IntPtr.Zero, 0) != 0) break;
                    voices.Add(new Voice { Handle = handle, Header = Marshal.AllocHGlobal(HeaderSize) });
                }
            }
            catch (DllNotFoundException)
            {
            }
        }

        public bool IsAvailable => voices.Count > 0 && !disposed;

        public void Play(SoundClip clip)
        {
            if (!IsAvailable || clip.Pointer == IntPtr.Zero) return;

            Voice voice = voices.FirstOrDefault(v => !v.Prepared || IsDone(v))
                          ?? voices.MinBy(v => v.Sequence)!;
            Release(voice, stop: true);

            var header = new WaveHeader { Data = clip.Pointer, BufferLength = (uint)clip.ByteLength };
            Marshal.StructureToPtr(header, voice.Header, false);
            if (waveOutPrepareHeader(voice.Handle, voice.Header, HeaderSize) != 0) return;
            voice.Prepared = true;
            voice.Sequence = ++sequence;
            if (waveOutWrite(voice.Handle, voice.Header, HeaderSize) != 0) Release(voice, stop: true);
        }

        public void StopAll()
        {
            if (disposed) return;
            foreach (var v in voices) Release(v, stop: true);
        }

        static bool IsDone(Voice v) => (Marshal.ReadInt32(v.Header, FlagsOffset) & WhdrDone) != 0;

        static void Release(Voice v, bool stop)
        {
            if (!v.Prepared) return;
            if (stop && !IsDone(v)) waveOutReset(v.Handle);
            waveOutUnprepareHeader(v.Handle, v.Header, HeaderSize);
            v.Prepared = false;
        }

        public void Dispose()
        {
            if (disposed) return;
            StopAll();
            foreach (var v in voices)
            {
                waveOutClose(v.Handle);
                Marshal.FreeHGlobal(v.Header);
            }
            voices.Clear();
            disposed = true;
        }
    }
}
