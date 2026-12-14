using System;
using System.IO;
using System.Media;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NexusVideojuegoEngine
{
    public sealed class AudioTerrorAmbiental : IDisposable
    {
        private readonly object _lock = new();
        private readonly SynchronizationContext? _uiContext;
        private SoundPlayer? _player;
        private MemoryStream? _wavStream;
        private CancellationTokenSource? _cts;
        private bool _disposed;

        public AudioTerrorAmbiental()
        {
            _uiContext = SynchronizationContext.Current;
        }

        public void IniciarEnSegundoPlano(int segundosDuracion = 18)
        {
            Detener();

            var cts = new CancellationTokenSource();
            _cts = cts;
            var uiSync = _uiContext;

            Task.Run(() =>
            {
                if (cts.IsCancellationRequested) return;

                byte[] wavBytes = GenerarWavTerrorAmbiental(segundosDuracion, sampleRate: 22050);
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

        public void DetenerConDesvanecimiento(int milisegundos = 350)
        {
            int pausa = Math.Max(0, Math.Min(1500, milisegundos));
            if (pausa > 0)
            {
                Thread.Sleep(pausa);
            }
            Detener();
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

        private static byte[] GenerarWavTerrorAmbiental(int segundos, int sampleRate)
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

            var rng = new Random(909);
            double faseGrave = 0.0;
            double faseDisonante = 0.0;
            double fasePulso = 0.0;
            double filtroRuido = 0.0;

            for (int i = 0; i < numMuestras; i++)
            {
                double t = (double)i / sampleRate;

                double fade = 1.0;
                if (t < 0.4) fade = Math.Min(fade, t / 0.4);
                if (t > segundos - 0.4) fade = Math.Min(fade, Math.Max(0.0, (segundos - t) / 0.4));

                // Frecuencias más audibles y balanceadas con el corte de radio
                double fGrave = 55.0 + 3.0 * Math.Sin(2.0 * Math.PI * 0.14 * t);
                double fDisonante = 82.5 + 4.5 * Math.Sin(2.0 * Math.PI * 0.23 * t);
                double fPulso = 145.0 + 22.0 * Math.Sin(2.0 * Math.PI * 0.75 * t);

                faseGrave += 2.0 * Math.PI * fGrave / sampleRate;
                faseDisonante += 2.0 * Math.PI * fDisonante / sampleRate;
                fasePulso += 2.0 * Math.PI * fPulso / sampleRate;

                double grave = Math.Sin(faseGrave) * 0.42;
                double disonancia = Math.Sin(faseDisonante) * 0.22;

                double envolventePulso = Math.Pow(Math.Max(0.0, Math.Sin(2.0 * Math.PI * 0.45 * t)), 10.0);
                double pulso = Math.Sin(fasePulso) * envolventePulso * 0.18;

                double glitch = 0.0;
                if ((t > 4.2 && t < 4.45) || (t > 11.1 && t < 11.4))
                {
                    double r = (rng.NextDouble() * 2.0) - 1.0;
                    filtroRuido = (0.75 * filtroRuido) + (0.25 * r);
                    glitch = filtroRuido * 0.12;
                }

                double muestra = Math.Tanh((grave + disonancia + pulso + glitch) * fade);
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
