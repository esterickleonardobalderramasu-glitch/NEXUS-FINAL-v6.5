using System;
using System.IO;
using System.Media;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NexusVideojuegoEngine
{
    public sealed class AudioMenuOrbital : IDisposable
    {
        private readonly object _lock = new();
        private readonly SynchronizationContext? _uiContext;
        private SoundPlayer? _player;
        private MemoryStream? _wavStream;
        private CancellationTokenSource? _cts;
        private bool _disposed;

        public AudioMenuOrbital()
        {
            _uiContext = SynchronizationContext.Current;
        }

        public void IniciarSuave(int segundosDuracion = 20)
        {
            Detener();

            var cts = new CancellationTokenSource();
            _cts = cts;
            var uiSync = _uiContext;

            Task.Run(() =>
            {
                if (cts.IsCancellationRequested) return;

                byte[] wavBytes = GenerarWavOrbitalSuave(segundosDuracion, sampleRate: 22050);
                if (cts.IsCancellationRequested) return;

                void ActivarEnUI()
                {
                    if (cts.IsCancellationRequested || _disposed) return;

                    lock (_lock)
                    {
                        if (cts.IsCancellationRequested || _disposed) return;

                        try
                        {
                            _wavStream?.Dispose();
                            _player?.Dispose();

                            _wavStream = new MemoryStream(wavBytes);
                            _player = new SoundPlayer(_wavStream);
                            _player.Load();
                            _player.PlayLooping();
                        }
                        catch
                        {
                        }
                    }
                }

                if (uiSync != null)
                {
                    uiSync.Post(_ => ActivarEnUI(), null);
                }
                else
                {
                    ActivarEnUI();
                }
            }, cts.Token);
        }

        public void Detener()
        {
            CancellationTokenSource? ctsActual;
            SoundPlayer? playerActual;
            MemoryStream? streamActual;

            lock (_lock)
            {
                ctsActual = _cts;
                _cts = null;

                playerActual = _player;
                _player = null;

                streamActual = _wavStream;
                _wavStream = null;
            }

            try { ctsActual?.Cancel(); } catch { }
            try { ctsActual?.Dispose(); } catch { }

            void LiberarEnUI()
            {
                if (playerActual != null)
                {
                    try { playerActual.Stop(); } catch { }
                    try { playerActual.Dispose(); } catch { }
                }

                if (streamActual != null)
                {
                    try { streamActual.Dispose(); } catch { }
                }
            }

            if (_uiContext != null)
            {
                try { _uiContext.Post(_ => LiberarEnUI(), null); }
                catch { LiberarEnUI(); }
            }
            else
            {
                LiberarEnUI();
            }
        }

        private static byte[] GenerarWavOrbitalSuave(int segundos, int sampleRate)
        {
            int numMuestras = segundos * sampleRate;
            int bytesPorMuestra = 2;
            int dataSize = numMuestras * bytesPorMuestra;

            using var ms = new MemoryStream(44 + dataSize);
            using var bw = new BinaryWriter(ms, Encoding.ASCII, leaveOpen: true);

            bw.Write(Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + dataSize);
            bw.Write(Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(sampleRate);
            bw.Write(sampleRate * bytesPorMuestra);
            bw.Write((short)bytesPorMuestra);
            bw.Write((short)16);
            bw.Write(Encoding.ASCII.GetBytes("data"));
            bw.Write(dataSize);

            var rng = new Random(707);
            double faseSub = 0.0;
            double fasePad = 0.0;
            double faseHilo = 0.0;
            double filtroSoplo = 0.0;

            for (int i = 0; i < numMuestras; i++)
            {
                double t = (double)i / sampleRate;

                double respiro = 0.78 + 0.22 * Math.Sin(2.0 * Math.PI * 0.08 * t);

                double fade = 1.0;
                if (t < 0.8) fade = Math.Min(fade, t / 0.8);
                if (t > segundos - 0.8) fade = Math.Min(fade, Math.Max(0.0, (segundos - t) / 0.8));

                // Frecuencias más audibles para que se distinga el drone orbital
                double fSub = 55.0 + 1.5 * Math.Sin(2.0 * Math.PI * 0.05 * t);
                double fPad = 110.0 + 2.0 * Math.Cos(2.0 * Math.PI * 0.07 * t);
                double fHilo = 220.0 + 6.0 * Math.Sin(2.0 * Math.PI * 0.04 * t);

                faseSub += 2.0 * Math.PI * fSub / sampleRate;
                fasePad += 2.0 * Math.PI * fPad / sampleRate;
                faseHilo += 2.0 * Math.PI * fHilo / sampleRate;

                double sub = Math.Sin(faseSub) * 0.38;
                double pad = (Math.Sin(fasePad) * 0.22) + (Math.Sin(fasePad * 1.5) * 0.10);
                double hiloCian = Math.Sin(faseHilo) * 0.05;

                double ruido = (rng.NextDouble() * 2.0) - 1.0;
                filtroSoplo = (0.96 * filtroSoplo) + (0.04 * ruido);
                double aireEstacion = filtroSoplo * 0.04;

                double muestra = Math.Tanh((sub + pad + hiloCian + aireEstacion) * respiro * fade);
                bw.Write((short)(muestra * short.MaxValue));
            }

            bw.Flush();
            return ms.ToArray();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Detener();
        }
    }
}
