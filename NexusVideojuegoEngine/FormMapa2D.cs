#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Numerics;
using System.Windows.Forms;
using NexusVideojuegoEngine.Models;
using NexusVideojuegoEngine.Models3D;

namespace NexusVideojuegoEngine
{
    public partial class FormMapa2D : Form
    {
        public PartidaCompletaDTO? PartidaActivaSQL { get; set; }

        // =====================================================================
        // PALETA OFICIAL: NEGRO OBSIDIANA + ROJO NEÓN
        // =====================================================================
        private static readonly Color ColorFondoObsidiana = Color.FromArgb(6, 8, 12);
        private static readonly Color ColorPlacaSueloA = Color.FromArgb(14, 17, 24);
        private static readonly Color ColorPlacaSueloB = Color.FromArgb(20, 25, 34);
        private static readonly Color ColorRejillaSuelo = Color.FromArgb(34, 41, 54);
        private static readonly Color ColorRojoNeon = Color.FromArgb(255, 24, 52);
        private static readonly Color ColorRojoIntenso = Color.FromArgb(255, 95, 115);
        private static readonly Color ColorPanelHud = Color.FromArgb(215, 10, 12, 18);

        // =====================================================================
        // MODELOS 3D MODULARES (CARPETA Models3D)
        // =====================================================================
        private ModeloObj3D _modeloJugador3D = null!;
        private JugadorAnimado3D _jugadorAnimado3D = null!;
        private ModeloObj3D _modeloRifle3D = null!;
        private ModeloObj3D _modeloGranada3D = null!;
        private ModeloObj3D _modeloGuadana3D = null!;

        private ModeloObj3D _modeloAcechador3D = null!;
        private ModeloObj3D _modeloCazador3D = null!;
        private ModeloObj3D _modeloBruto3D = null!;

        // Estructuras 3D de la estación espacial
        private ModeloObj3D _modeloBarricada3D = null!;
        private ModeloObj3D _modeloColumnaEstacion3D = null!;
        private ModeloObj3D _modeloMuroPerimetral3D = null!;
        private ModeloObj3D _modeloReactorContencion3D = null!;
        private ModeloObj3D _modeloArcoTecho3D = null!;
        private TemaEstacion _temaEstacionActual = TemaEstacion.ObsidianaNeon;
        private Color? _colorNeonEstacion = null;

        // =====================================================================
        // MOTOR Y ESTADO DEL JUEGO (CON DELTA-TIME REAL)
        // =====================================================================
        private readonly System.Windows.Forms.Timer _gameTimer;
        private readonly Stopwatch _relojJuego = new Stopwatch();
        private long _ultimoTickMs = 0;
        private readonly Random _rng = new Random();
        private readonly HashSet<Keys> _teclasPresionadas = new HashSet<Keys>();

        private const float MapaAncho = 2200f;
        private const float MapaAlto = 2200f;

        // Jugador (Operador Cyber-Ninja)
        private float _jugadorX = 1100f;
        private float _jugadorY = 1100f;
        private float _jugadorZ = 0f;
        private float _anguloMira = 0f;
        private float _pitchMira = -0.04f;
        private float _saludJugador = 100f;
        private const float SaludMaxima = 100f;
        private float _energiaDash = 100f;
        private float _timerDash = 0f;
        private float _dirDashX = 0f;
        private float _dirDashY = 0f;
        private float _timerInvulnerable = 0f;
        private float _pasoAnimacion = 0f;

        // Arsenal: Carabina Bullpup, Guadaña "Segadora" y Granada Esférica
        private int _municionActual = 30;
        private const int MunicionMaxima = 30;
        private float _timerRecarga = 0f;
        private float _cooldownDisparo = 0f;
        private float _retrocesoRifle = 0f;
        private float _destelloDisparo = 0f;

        private float _timerAtaqueGuadana = 0f;
        private const float DuracionAtaqueGuadana = 0.28f;
        private float _cooldownGuadana = 0f;
        private readonly HashSet<int> _enemigosGolpeadosEnCorte = new HashSet<int>();

        private int _granadasDisponibles = 3;
        private float _timerRecargaGranada = 0f;
        private float _cooldownLanzarGranada = 0f;

        // Cámara 3ra Persona Sobre el Hombro Derecho
        private Vector3 _camPos = new Vector3(960f, 1072f, 64f);
        private Vector3 _camForward = new Vector3(1f, 0f, 0f);
        private Vector3 _camRight = new Vector3(0f, -1f, 0f);
        private Vector3 _camUp = new Vector3(0f, 0f, 1f);
        private float _fovFactor = 1.0f;
        private float _sacudidaCamara = 0f;
        private bool _cursorBloqueado = false;
        private bool _disparandoMouse = false;

        // Oleadas y puntuación
        private int _oleadaActual = 1;
        private int _puntuacion = 0;
        private int _bajasTotales = 0;
        private float _timerSiguienteOleada = 0f;
        private bool _juegoPausado = false;
        private bool _juegoTerminado = false;
        private int _siguienteIdEnemigo = 1;

        // Entidades y estructuras
        private readonly List<Estructura3D> _estructuras = new List<Estructura3D>();
        private readonly List<EnemigoInfestado> _enemigos = new List<EnemigoInfestado>();
        private readonly List<ProyectilPlasma> _proyectiles = new List<ProyectilPlasma>();
        private readonly List<GranadaLanzada3D> _granadasActivas = new List<GranadaLanzada3D>();
        private readonly List<OndaChoque> _ondasChoque = new List<OndaChoque>();
        private readonly List<ParticulaEfecto> _particulas = new List<ParticulaEfecto>();

        // Buffer de renderizado 3D + Caché de recursos GDI+
        private readonly List<TrianguloRenderizado> _bufferTriangulos = new List<TrianguloRenderizado>(8192);
        private readonly Dictionary<int, SolidBrush> _cacheBrochas = new Dictionary<int, SolidBrush>(512);

        // =====================================================================
        // CLASES INTERNAS
        // =====================================================================
        private enum TipoEstructura
        {
            Barricada,
            Columna,
            MuroPerimetral,
            ReactorContencion,
            ArcoTecho
        }

        private sealed class Estructura3D
        {
            public TipoEstructura Tipo;
            public float X;
            public float Y;
            public float Z;
            public float RotZ;
            public float Escala;
            public RectangleF Collider;
            public bool TieneColision;
        }

        private enum TipoInfestado
        {
            Acechador,
            Cazador,
            Bruto
        }

        private sealed class EnemigoInfestado
        {
            public int Id;
            public TipoInfestado Tipo;
            public float X;
            public float Y;
            public float Angulo;
            public float Salud;
            public float SaludMax;
            public float Velocidad;
            public float RadioColision;
            public float EscalaModelo;
            public float CooldownAtaque;
            public float FlashImpacto;
            public float FaseAnim;
        }

        private sealed class ProyectilPlasma
        {
            public float X;
            public float Y;
            public float Z;
            public float Vx;
            public float Vy;
            public float Vz;
            public float Vida;
            public float Dano;
        }

        private sealed class GranadaLanzada3D
        {
            public float X;
            public float Y;
            public float Z;
            public float Vx;
            public float Vy;
            public float Vz;
            public float RotX;
            public float RotY;
            public float RotZ;
            public float TiempoRestante;
        }

        private sealed class OndaChoque
        {
            public float X;
            public float Y;
            public float RadioActual;
            public float RadioMax;
            public float Vida;
            public float VidaMax;
            public Color ColorOnda;
        }

        private sealed class ParticulaEfecto
        {
            public float X;
            public float Y;
            public float Z;
            public float Vx;
            public float Vy;
            public float Vz;
            public float Tamano;
            public float Vida;
            public float VidaMax;
            public Color ColorParticula;
        }

        private struct TrianguloRenderizado
        {
            public PointF P1;
            public PointF P2;
            public PointF P3;
            public float Profundidad;
            public Color ColorFinal;
            public bool Emisivo;
        }

        // =====================================================================
        // CONSTRUCTOR E INICIALIZACIÓN
        // =====================================================================
        public FormMapa2D()
        {
            InitializeComponent();

            Text = "NEXUS ENGINE // SECTOR OBSIDIANA (3RA PERSONA PBR)";
            BackColor = ColorFondoObsidiana;
            DoubleBuffered = true;
            KeyPreview = true;
            WindowState = FormWindowState.Maximized;

            InicializarModelos3D();
            ConstruirEstructurasEstacion();
            ReiniciarPartida();

            KeyDown += FormMapa2D_KeyDown;
            KeyUp += FormMapa2D_KeyUp;
            MouseMove += FormMapa2D_MouseMove;
            MouseDown += FormMapa2D_MouseDown;
            MouseUp += FormMapa2D_MouseUp;
            MouseWheel += FormMapa2D_MouseWheel;
            Activated += (_, _) => ActualizarEstadoCursor(true);
            Deactivate += (_, _) => ActualizarEstadoCursor(false);
            FormClosing += (_, _) =>
            {
                ActualizarEstadoCursor(false);
                foreach (SolidBrush b in _cacheBrochas.Values) b.Dispose();
                _cacheBrochas.Clear();
            };

            _relojJuego.Start();
            _ultimoTickMs = _relojJuego.ElapsedMilliseconds;
            _gameTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _gameTimer.Tick += GameTimer_Tick;
            _gameTimer.Start();
        }

        private SolidBrush ObtenerBrocha(Color c)
        {
            int argb = c.ToArgb();
            if (!_cacheBrochas.TryGetValue(argb, out SolidBrush? b))
            {
                b = new SolidBrush(c);
                _cacheBrochas[argb] = b;
            }
            return b;
        }

        private void ActualizarEstadoCursor(bool capturar)
        {
            if (capturar && !_juegoPausado && !_juegoTerminado)
            {
                if (!_cursorBloqueado)
                {
                    _cursorBloqueado = true;
                    Cursor.Hide();
                }
                CentrarCursorEnVentana();
            }
            else
            {
                if (_cursorBloqueado)
                {
                    _cursorBloqueado = false;
                    Cursor.Show();
                }
            }
        }

        private void CentrarCursorEnVentana()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            Cursor.Position = PointToScreen(new Point(ClientSize.Width / 2, ClientSize.Height / 2));
        }

        private void InicializarModelos3D()
        {
            string assetsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");

            _modeloJugador3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "jugador.obj"), Color.FromArgb(40, 46, 58), false)
                               ?? JugadorModel3D.CrearCyberNinjaSigilo();

            _jugadorAnimado3D = new JugadorAnimado3D(_modeloJugador3D, alturaReferencia: 52f);

            _modeloRifle3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "rifle.obj"), Color.FromArgb(36, 42, 52), false)
                             ?? ArsenalModel3D.CrearCarabinaBullpup();

            _modeloGranada3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "granada.obj"), Color.FromArgb(32, 38, 48), false)
                               ?? ArsenalModel3D.CrearGranadaEsfericaNeon();

            _modeloGuadana3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "guadana.obj"), Color.FromArgb(36, 42, 52), false)
                               ?? ArsenalModel3D.CrearGuadanaSegadora();

            _modeloAcechador3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "infectado.obj"), Color.FromArgb(110, 30, 38), false)
                                 ?? EnemigosModel3D.CrearInfestadoAcechador();

            _modeloCazador3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "cazador.obj"), Color.FromArgb(95, 25, 32), false)
                               ?? EnemigosModel3D.CrearInfestadoCazador();

            _modeloBruto3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "mutante.obj"), Color.FromArgb(85, 22, 28), false)
                             ?? EnemigosModel3D.CrearInfestadoBruto();

            // Estructuras modulares 3D de la estación espacial
            _modeloBarricada3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "barricada.obj"), Color.FromArgb(34, 40, 52), false)
                                 ?? EstructurasModel3D.CrearBarricadaTactica();

            _modeloColumnaEstacion3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "columna.obj"), Color.FromArgb(34, 40, 52), false)
                                       ?? EstructurasModel3D.CrearColumnaEstacion();

            _modeloMuroPerimetral3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "muro.obj"), Color.FromArgb(24, 28, 38), false)
                                      ?? EstructurasModel3D.CrearMuroPerimetral();

            _modeloReactorContencion3D = ModeloObj3D.CargarDesdeArchivo(Path.Combine(assetsDir, "reactor.obj"), Color.FromArgb(34, 40, 52), false)
                                         ?? EstructurasModel3D.CrearReactorContencion();

            _modeloArcoTecho3D = EstructurasModel3D.CrearArcoTechoEstacion();
        }

        private void ConstruirEstructurasEstacion()
        {
            _estructuras.Clear();

            // 1. Cuatro columnas principales de soporte
            float[] pilares = { 560f, 1640f };
            foreach (float px in pilares)
            {
                foreach (float py in pilares)
                {
                    _estructuras.Add(new Estructura3D
                    {
                        Tipo = TipoEstructura.Columna,
                        X = px,
                        Y = py,
                        RotZ = 0f,
                        Escala = 1.0f,
                        Collider = new RectangleF(px - 34f, py - 34f, 68f, 68f),
                        TieneColision = true
                    });
                }
            }

            // 2. Vigas superiores del techo apoyadas exactamente sobre las 4 columnas (Y = 1100 ± 540)
            foreach (float px in pilares)
            {
                _estructuras.Add(new Estructura3D
                {
                    Tipo = TipoEstructura.ArcoTecho,
                    X = px,
                    Y = 1100f,
                    RotZ = 0f,
                    Escala = 1.0f,
                    TieneColision = false
                });
            }

            // 3. Cuatro Reactores / Cápsulas de Contención en los cuadrantes exteriores
            float[] reactores = { 330f, 1870f };
            foreach (float rx in reactores)
            {
                foreach (float ry in reactores)
                {
                    _estructuras.Add(new Estructura3D
                    {
                        Tipo = TipoEstructura.ReactorContencion,
                        X = rx,
                        Y = ry,
                        RotZ = 0f,
                        Escala = 1.0f,
                        Collider = new RectangleF(rx - 35f, ry - 35f, 70f, 70f),
                        TieneColision = true
                    });
                }
            }

            // 4. Barricadas tácticas alrededor del sector central
            AgregarBarricada(1100f, 820f, MathF.PI * 0.5f);
            AgregarBarricada(1100f, 1380f, -MathF.PI * 0.5f);
            AgregarBarricada(820f, 1100f, 0f);
            AgregarBarricada(1380f, 1100f, MathF.PI);

            // 5. Mamparos perimetrales modulares
            for (float pos = 140f; pos <= MapaAncho - 140f; pos += 200f)
            {
                _estructuras.Add(new Estructura3D
                {
                    Tipo = TipoEstructura.MuroPerimetral,
                    X = pos,
                    Y = 40f,
                    RotZ = MathF.PI * 0.5f,
                    Escala = 1.0f,
                    Collider = new RectangleF(pos - 100f, 20f, 200f, 40f),
                    TieneColision = true
                });
                _estructuras.Add(new Estructura3D
                {
                    Tipo = TipoEstructura.MuroPerimetral,
                    X = pos,
                    Y = MapaAlto - 40f,
                    RotZ = MathF.PI * 0.5f,
                    Escala = 1.0f,
                    Collider = new RectangleF(pos - 100f, MapaAlto - 60f, 200f, 40f),
                    TieneColision = true
                });
                _estructuras.Add(new Estructura3D
                {
                    Tipo = TipoEstructura.MuroPerimetral,
                    X = 40f,
                    Y = pos,
                    RotZ = 0f,
                    Escala = 1.0f,
                    Collider = new RectangleF(20f, pos - 100f, 40f, 200f),
                    TieneColision = true
                });
                _estructuras.Add(new Estructura3D
                {
                    Tipo = TipoEstructura.MuroPerimetral,
                    X = MapaAncho - 40f,
                    Y = pos,
                    RotZ = 0f,
                    Escala = 1.0f,
                    Collider = new RectangleF(MapaAncho - 60f, pos - 100f, 40f, 200f),
                    TieneColision = true
                });
            }
        }

        private void AgregarBarricada(float x, float y, float rotZ)
        {
            bool horizontal = Math.Abs(MathF.Sin(rotZ)) > 0.7f;
            float w = horizontal ? 92f : 38f;
            float h = horizontal ? 38f : 92f;
            _estructuras.Add(new Estructura3D
            {
                Tipo = TipoEstructura.Barricada,
                X = x,
                Y = y,
                RotZ = rotZ,
                Escala = 1.0f,
                Collider = new RectangleF(x - w * 0.5f, y - h * 0.5f, w, h),
                TieneColision = true
            });
        }

        private void ReiniciarPartida()
        {
            _jugadorX = 1100f;
            _jugadorY = 1100f;
            _jugadorZ = 0f;
            _anguloMira = 0f;
            _pitchMira = -0.04f;
            _saludJugador = SaludMaxima;
            _energiaDash = 100f;
            _municionActual = MunicionMaxima;
            _timerRecarga = 0f;
            _granadasDisponibles = 3;
            _timerRecargaGranada = 0f;
            _timerAtaqueGuadana = 0f;

            _oleadaActual = 1;
            _puntuacion = 0;
            _bajasTotales = 0;
            _juegoPausado = false;
            _juegoTerminado = false;

            _enemigos.Clear();
            _proyectiles.Clear();
            _granadasActivas.Clear();
            _ondasChoque.Clear();
            _particulas.Clear();

            ActualizarEstadoCursor(true);
            GenerarOleada(_oleadaActual);
        }

        private void GenerarOleada(int numeroOleada)
        {
            int cantidadTotal = 5 + numeroOleada * 3;
            for (int i = 0; i < cantidadTotal; i++)
            {
                float ex, ey;
                int borde = _rng.Next(4);
                switch (borde)
                {
                    case 0: ex = _rng.Next(180, (int)MapaAncho - 180); ey = 160f; break;
                    case 1: ex = _rng.Next(180, (int)MapaAncho - 180); ey = MapaAlto - 160f; break;
                    case 2: ex = 160f; ey = _rng.Next(180, (int)MapaAlto - 180); break;
                    default: ex = MapaAncho - 160f; ey = _rng.Next(180, (int)MapaAlto - 180); break;
                }

                int roll = _rng.Next(100);
                TipoInfestado tipo = TipoInfestado.Acechador;
                if (numeroOleada >= 2 && roll >= 78)
                    tipo = TipoInfestado.Bruto;
                else if (roll >= 45)
                    tipo = TipoInfestado.Cazador;

                var enemigo = new EnemigoInfestado
                {
                    Id = _siguienteIdEnemigo++,
                    Tipo = tipo,
                    X = ex,
                    Y = ey,
                    FaseAnim = (float)(_rng.NextDouble() * Math.PI * 2)
                };

                switch (tipo)
                {
                    case TipoInfestado.Acechador:
                        enemigo.SaludMax = 55f + numeroOleada * 8f;
                        enemigo.Velocidad = 180f + Math.Min(65f, numeroOleada * 5f);
                        enemigo.RadioColision = 22f;
                        enemigo.EscalaModelo = 1.0f;
                        break;
                    case TipoInfestado.Cazador:
                        enemigo.SaludMax = 85f + numeroOleada * 12f;
                        enemigo.Velocidad = 230f + Math.Min(75f, numeroOleada * 6f);
                        enemigo.RadioColision = 24f;
                        enemigo.EscalaModelo = 1.08f;
                        break;
                    case TipoInfestado.Bruto:
                        enemigo.SaludMax = 240f + numeroOleada * 35f;
                        enemigo.Velocidad = 115f + Math.Min(35f, numeroOleada * 3f);
                        enemigo.RadioColision = 36f;
                        enemigo.EscalaModelo = 1.32f;
                        break;
                }

                enemigo.Salud = enemigo.SaludMax;
                _enemigos.Add(enemigo);
            }
        }

        // =====================================================================
        // CONTROLES DE 3RA PERSONA
        // =====================================================================
        private void FormMapa2D_KeyDown(object? sender, KeyEventArgs e)
        {
            _teclasPresionadas.Add(e.KeyCode);
            if (e.KeyCode == Keys.F2)
            {
                AbrirEditorEstacionForms();
                return;
            }

            if (e.KeyCode == Keys.P || e.KeyCode == Keys.Escape)
            {
                if (!_juegoTerminado)
                {
                    _juegoPausado = !_juegoPausado;
                    ActualizarEstadoCursor(!_juegoPausado);
                }
                return;
            }

            if (_juegoTerminado && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.R))
            {
                ReiniciarPartida();
                return;
            }

            if (_juegoPausado || _juegoTerminado) return;

            if (e.KeyCode == Keys.Q)
                ActivarAtaqueGuadana();

            if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3 || e.KeyCode == Keys.G)
                LanzarGranadaEsferica();

            if (e.KeyCode == Keys.F || e.KeyCode == Keys.ShiftKey)
                ActivarDashCyberNinja();

            if (e.KeyCode == Keys.R && _municionActual < MunicionMaxima && _timerRecarga <= 0f)
                _timerRecarga = 1.25f;
        }

        private void FormMapa2D_KeyUp(object? sender, KeyEventArgs e)
        {
            _teclasPresionadas.Remove(e.KeyCode);
        }

        private void FormMapa2D_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_juegoPausado || _juegoTerminado || !_cursorBloqueado) return;

            int cx = ClientSize.Width / 2;
            int cy = ClientSize.Height / 2;
            int dx = e.X - cx;
            int dy = e.Y - cy;

            if (dx == 0 && dy == 0) return;

            _anguloMira = NormalizarAngulo(_anguloMira - dx * 0.0026f);
            _pitchMira = Math.Clamp(_pitchMira - dy * 0.0018f, -0.35f, 0.30f);
            CentrarCursorEnVentana();
        }

        private void FormMapa2D_MouseDown(object? sender, MouseEventArgs e)
        {
            if (_juegoPausado || _juegoTerminado) return;

            if (!_cursorBloqueado)
            {
                ActualizarEstadoCursor(true);
                return;
            }

            if (e.Button == MouseButtons.Left)
                _disparandoMouse = true;
            else if (e.Button == MouseButtons.Right)
                ActivarAtaqueGuadana();
        }

        private void FormMapa2D_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                _disparandoMouse = false;
        }

        private void FormMapa2D_MouseWheel(object? sender, MouseEventArgs e)
        {
            _fovFactor = Math.Clamp(_fovFactor + (e.Delta > 0 ? 0.10f : -0.10f), 0.85f, 1.45f);
        }

        // =====================================================================
        // HABILIDADES DE COMBATE
        // =====================================================================
        private void DispararCarabinaBullpup()
        {
            if (_cooldownDisparo > 0f || _timerRecarga > 0f) return;

            if (_municionActual <= 0)
            {
                _timerRecarga = 1.25f;
                return;
            }

            _municionActual--;
            _cooldownDisparo = 0.11f;
            _retrocesoRifle = 4.5f;
            _destelloDisparo = 0.07f;
            _sacudidaCamara = Math.Max(_sacudidaCamara, 1.6f);

            float cos = MathF.Cos(_anguloMira);
            float sin = MathF.Sin(_anguloMira);

            float bocaX = _jugadorX + cos * 30f + sin * 9.5f;
            float bocaY = _jugadorY + sin * 30f - cos * 9.5f;
            float bocaZ = 31f;

            Vector3 objetivoMira = _camPos + _camForward * 650f;
            Vector3 dirTiro = Vector3.Normalize(objetivoMira - new Vector3(bocaX, bocaY, bocaZ));

            float velBala = 1280f;
            _proyectiles.Add(new ProyectilPlasma
            {
                X = bocaX,
                Y = bocaY,
                Z = bocaZ,
                Vx = dirTiro.X * velBala,
                Vy = dirTiro.Y * velBala,
                Vz = dirTiro.Z * velBala,
                Vida = 1.15f,
                Dano = 28f
            });

            GenerarChispasNeon(bocaX, bocaY, bocaZ, 4);
        }

        private void ActivarAtaqueGuadana()
        {
            if (_cooldownGuadana > 0f || _timerAtaqueGuadana > 0f) return;

            _timerAtaqueGuadana = DuracionAtaqueGuadana;
            _cooldownGuadana = 0.48f;
            _destelloDisparo = 0.18f;
            _enemigosGolpeadosEnCorte.Clear();
            _sacudidaCamara = Math.Max(_sacudidaCamara, 4.0f);

            float corteX = _jugadorX + MathF.Cos(_anguloMira) * 52f;
            float corteY = _jugadorY + MathF.Sin(_anguloMira) * 52f;
            _ondasChoque.Add(new OndaChoque
            {
                X = corteX,
                Y = corteY,
                RadioActual = 25f,
                RadioMax = 125f,
                Vida = 0.24f,
                VidaMax = 0.24f,
                ColorOnda = ColorRojoNeon
            });
        }

        private void LanzarGranadaEsferica()
        {
            if (_granadasDisponibles <= 0 || _cooldownLanzarGranada > 0f) return;

            _granadasDisponibles--;
            _cooldownLanzarGranada = 0.45f;

            float cos = MathF.Cos(_anguloMira);
            float sin = MathF.Sin(_anguloMira);
            float impulsoH = 440f + _pitchMira * 320f;

            _granadasActivas.Add(new GranadaLanzada3D
            {
                X = _jugadorX + cos * 20f + sin * 8f,
                Y = _jugadorY + sin * 20f - cos * 8f,
                Z = 36f,
                Vx = cos * impulsoH,
                Vy = sin * impulsoH,
                Vz = 215f + _pitchMira * 260f,
                TiempoRestante = 1.05f
            });
        }

        private void ActivarDashCyberNinja()
        {
            if (_energiaDash < 35f || _timerDash > 0f) return;

            ObtenerVectorMovimientoRelativo(out float moveX, out float moveY);
            if (Math.Abs(moveX) < 0.01f && Math.Abs(moveY) < 0.01f)
            {
                moveX = MathF.Cos(_anguloMira);
                moveY = MathF.Sin(_anguloMira);
            }

            _energiaDash -= 35f;
            _timerDash = 0.16f;
            _timerInvulnerable = 0.25f;
            _destelloDisparo = 0.15f;
            _dirDashX = moveX;
            _dirDashY = moveY;
            GenerarChispasNeon(_jugadorX, _jugadorY, 24f, 10);
        }

        private void ObtenerVectorMovimientoRelativo(out float outX, out float outY)
        {
            float adelante = 0f;
            float lateral = 0f;

            if (_teclasPresionadas.Contains(Keys.W)) adelante += 1f;
            if (_teclasPresionadas.Contains(Keys.S)) adelante -= 1f;
            if (_teclasPresionadas.Contains(Keys.D)) lateral += 1f;
            if (_teclasPresionadas.Contains(Keys.A)) lateral -= 1f;

            float cos = MathF.Cos(_anguloMira);
            float sin = MathF.Sin(_anguloMira);

            float wx = cos * adelante + sin * lateral;
            float wy = sin * adelante - cos * lateral;

            float mag = MathF.Sqrt(wx * wx + wy * wy);
            if (mag > 0.001f)
            {
                outX = wx / mag;
                outY = wy / mag;
            }
            else
            {
                outX = 0f;
                outY = 0f;
            }
        }

        // =====================================================================
        // BUCLE PRINCIPAL DE SIMULACIÓN CON DELTA-TIME REAL
        // =====================================================================
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            long ahoraMs = _relojJuego.ElapsedMilliseconds;
            float dt = Math.Clamp((ahoraMs - _ultimoTickMs) / 1000f, 0.005f, 0.05f);
            _ultimoTickMs = ahoraMs;

            if (_juegoPausado || _juegoTerminado)
            {
                Invalidate();
                return;
            }

            ActualizarJugador(dt);
            ActualizarCamaraTerceraPersona(dt);
            ActualizarArsenalYProyectiles(dt);
            ActualizarGranadas3D(dt);
            ActualizarEnemigosInfestados(dt);
            ActualizarEfectos(dt);

            if (_enemigos.Count == 0)
            {
                _timerSiguienteOleada += dt;
                if (_timerSiguienteOleada >= 2.0f)
                {
                    _timerSiguienteOleada = 0f;
                    _oleadaActual++;
                    _saludJugador = Math.Min(SaludMaxima, _saludJugador + 20f);
                    GenerarOleada(_oleadaActual);
                }
            }

            Invalidate();
        }

        private void ActualizarJugador(float dt)
        {
            if (_teclasPresionadas.Contains(Keys.Left)) _anguloMira = NormalizarAngulo(_anguloMira + 2.3f * dt);
            if (_teclasPresionadas.Contains(Keys.Right)) _anguloMira = NormalizarAngulo(_anguloMira - 2.3f * dt);
            if (_teclasPresionadas.Contains(Keys.Up)) _pitchMira = Math.Clamp(_pitchMira + 1.1f * dt, -0.35f, 0.30f);
            if (_teclasPresionadas.Contains(Keys.Down)) _pitchMira = Math.Clamp(_pitchMira - 1.1f * dt, -0.35f, 0.30f);

            _energiaDash = Math.Min(100f, _energiaDash + 22f * dt);
            if (_timerInvulnerable > 0f) _timerInvulnerable -= dt;
            if (_cooldownDisparo > 0f) _cooldownDisparo -= dt;
            if (_cooldownGuadana > 0f) _cooldownGuadana -= dt;
            if (_cooldownLanzarGranada > 0f) _cooldownLanzarGranada -= dt;
            if (_retrocesoRifle > 0f) _retrocesoRifle = Math.Max(0f, _retrocesoRifle - 34f * dt);
            if (_destelloDisparo > 0f) _destelloDisparo = Math.Max(0f, _destelloDisparo - dt);

            if (_timerRecarga > 0f)
            {
                _timerRecarga -= dt;
                if (_timerRecarga <= 0f) _municionActual = MunicionMaxima;
            }

            if (_granadasDisponibles < 3)
            {
                _timerRecargaGranada += dt;
                if (_timerRecargaGranada >= 6.0f)
                {
                    _timerRecargaGranada = 0f;
                    _granadasDisponibles++;
                }
            }

            float vx = 0f, vy = 0f;
            if (_timerDash > 0f)
            {
                _timerDash -= dt;
                vx = _dirDashX * 760f;
                vy = _dirDashY * 760f;
            }
            else
            {
                ObtenerVectorMovimientoRelativo(out float mx, out float my);
                if (Math.Abs(mx) > 0.01f || Math.Abs(my) > 0.01f)
                {
                    vx = mx * 305f;
                    vy = my * 305f;
                    _pasoAnimacion += dt * 12f;
                }
                else
                {
                    _pasoAnimacion = 0f;
                }
            }

            MoverConColision(ref _jugadorX, ref _jugadorY, vx * dt, vy * dt, 22f);

            if (_disparandoMouse || _teclasPresionadas.Contains(Keys.Space))
            {
                DispararCarabinaBullpup();
            }
            float rapidez = MathF.Sqrt((vx * vx) + (vy * vy));
            float factorVelocidad = Math.Clamp(rapidez / 305f, 0f, 2f);
            _jugadorAnimado3D.Actualizar(dt, factorVelocidad, _timerDash > 0f, _timerAtaqueGuadana > 0f);
        }

        private void ActualizarCamaraTerceraPersona(float dt)
        {
            if (_sacudidaCamara > 0f)
                _sacudidaCamara = Math.Max(0f, _sacudidaCamara - 35f * dt);

            float cos = MathF.Cos(_anguloMira);
            float sin = MathF.Sin(_anguloMira);

            Vector3 forwardPlano = new Vector3(cos, sin, 0f);
            Vector3 rightPlano = new Vector3(sin, -cos, 0f);

            float distDetras = 114f / _fovFactor;
            float offsetHombroDerecho = 28f;
            float alturaOjoCamara = 58f - _pitchMira * 32f;

            Vector3 shake = _sacudidaCamara > 0f
                ? new Vector3(
                    (float)(_rng.NextDouble() - 0.5) * _sacudidaCamara * 0.6f,
                    (float)(_rng.NextDouble() - 0.5) * _sacudidaCamara * 0.6f,
                    (float)(_rng.NextDouble() - 0.5) * _sacudidaCamara * 0.6f)
                : Vector3.Zero;

            _camPos = new Vector3(_jugadorX, _jugadorY, _jugadorZ + alturaOjoCamara)
                      - forwardPlano * distDetras
                      + rightPlano * offsetHombroDerecho
                      + shake;

            Vector3 puntoMira = new Vector3(_jugadorX, _jugadorY, _jugadorZ + 38f + _pitchMira * 240f)
                                + forwardPlano * 320f
                                + rightPlano * 16f;

            _camForward = Vector3.Normalize(puntoMira - _camPos);
            Vector3 worldUp = new Vector3(0f, 0f, 1f);
            _camRight = Vector3.Normalize(Vector3.Cross(_camForward, worldUp));
            _camUp = Vector3.Cross(_camRight, _camForward);
        }

        private void ActualizarArsenalYProyectiles(float dt)
        {
            if (_timerAtaqueGuadana > 0f)
            {
                _timerAtaqueGuadana -= dt;
                const float alcanceGuadana = 135f;

                for (int i = _enemigos.Count - 1; i >= 0; i--)
                {
                    EnemigoInfestado en = _enemigos[i];
                    if (_enemigosGolpeadosEnCorte.Contains(en.Id)) continue;

                    float dx = en.X - _jugadorX;
                    float dy = en.Y - _jugadorY;
                    float dist = MathF.Sqrt(dx * dx + dy * dy);
                    if (dist <= alcanceGuadana + en.RadioColision)
                    {
                        float angEnemigo = MathF.Atan2(dy, dx);
                        float diff = NormalizarAngulo(angEnemigo - _anguloMira);
                        if (Math.Abs(diff) <= 1.40f)
                        {
                            _enemigosGolpeadosEnCorte.Add(en.Id);
                            if (dist > 1f)
                            {
                                MoverConColision(ref en.X, ref en.Y, (dx / dist) * 45f, (dy / dist) * 45f, en.RadioColision);
                            }
                            AplicarDanoEnemigo(i, 95f);
                        }
                    }
                }
            }

            for (int i = _proyectiles.Count - 1; i >= 0; i--)
            {
                ProyectilPlasma p = _proyectiles[i];
                p.X += p.Vx * dt;
                p.Y += p.Vy * dt;
                p.Z += p.Vz * dt;
                p.Vida -= dt;

                if (p.Vida <= 0f || p.Z <= 0f || ColisionaConEstacion(p.X, p.Y, 4f))
                {
                    GenerarChispasNeon(p.X, p.Y, Math.Max(2f, p.Z), 5);
                    _proyectiles.RemoveAt(i);
                    continue;
                }

                bool impacto = false;
                for (int j = _enemigos.Count - 1; j >= 0; j--)
                {
                    EnemigoInfestado en = _enemigos[j];
                    float dx = p.X - en.X;
                    float dy = p.Y - en.Y;
                    float alturaMax = en.Tipo == TipoInfestado.Bruto ? 64f : 48f;
                    if (dx * dx + dy * dy <= (en.RadioColision + 8f) * (en.RadioColision + 8f) && p.Z <= alturaMax)
                    {
                        AplicarDanoEnemigo(j, p.Dano);
                        impacto = true;
                        break;
                    }
                }

                if (impacto) _proyectiles.RemoveAt(i);
            }
        }

        private void ActualizarGranadas3D(float dt)
        {
            for (int i = _granadasActivas.Count - 1; i >= 0; i--)
            {
                GranadaLanzada3D g = _granadasActivas[i];
                g.X += g.Vx * dt;
                g.Y += g.Vy * dt;
                g.Z += g.Vz * dt;
                g.Vz -= 540f * dt;

                if (ColisionaConEstacion(g.X, g.Y, 6f))
                {
                    g.Vx *= -0.5f;
                    g.Vy *= -0.5f;
                }

                if (g.Z < 5f)
                {
                    g.Z = 5f;
                    g.Vz = Math.Abs(g.Vz) * 0.35f;
                    g.Vx *= 0.65f;
                    g.Vy *= 0.65f;
                }

                g.RotX += 420f * dt;
                g.RotY += 310f * dt;
                g.RotZ += 260f * dt;
                g.TiempoRestante -= dt;

                if (g.TiempoRestante <= 0f)
                {
                    DetonarGranadaEsferica(g.X, g.Y);
                    _granadasActivas.RemoveAt(i);
                }
            }
        }

        private void DetonarGranadaEsferica(float gx, float gy)
        {
            _sacudidaCamara = Math.Max(_sacudidaCamara, 12f);
            _destelloDisparo = 0.22f;

            _ondasChoque.Add(new OndaChoque
            {
                X = gx,
                Y = gy,
                RadioActual = 15f,
                RadioMax = 190f,
                Vida = 0.35f,
                VidaMax = 0.35f,
                ColorOnda = ColorRojoNeon
            });

            GenerarChispasNeon(gx, gy, 18f, 24);

            const float radioExplosion = 190f;
            for (int i = _enemigos.Count - 1; i >= 0; i--)
            {
                EnemigoInfestado en = _enemigos[i];
                float dx = en.X - gx;
                float dy = en.Y - gy;
                float dist = MathF.Sqrt(dx * dx + dy * dy);
                if (dist <= radioExplosion + en.RadioColision)
                {
                    float factor = 1f - Math.Clamp(dist / (radioExplosion + en.RadioColision), 0f, 0.75f);
                    AplicarDanoEnemigo(i, 195f * factor);
                }
            }
        }

        private void ActualizarEnemigosInfestados(float dt)
        {
            for (int i = 0; i < _enemigos.Count; i++)
            {
                EnemigoInfestado en = _enemigos[i];
                en.FaseAnim += dt * (en.Tipo == TipoInfestado.Cazador ? 13f : 8f);
                if (en.CooldownAtaque > 0f) en.CooldownAtaque -= dt;
                if (en.FlashImpacto > 0f) en.FlashImpacto = Math.Max(0f, en.FlashImpacto - dt);

                float dx = _jugadorX - en.X;
                float dy = _jugadorY - en.Y;
                float dist = MathF.Sqrt(dx * dx + dy * dy);
                if (dist > 1f)
                {
                    en.Angulo = MathF.Atan2(dy, dx);
                    float dirX = dx / dist;
                    float dirY = dy / dist;

                    float sepX = 0f, sepY = 0f;
                    for (int j = 0; j < _enemigos.Count; j++)
                    {
                        if (i == j) continue;
                        float ox = en.X - _enemigos[j].X;
                        float oy = en.Y - _enemigos[j].Y;
                        float d2 = ox * ox + oy * oy;
                        float minSep = en.RadioColision + _enemigos[j].RadioColision + 6f;
                        if (d2 > 0.1f && d2 < minSep * minSep)
                        {
                            float d = MathF.Sqrt(d2);
                            sepX += (ox / d) * 90f;
                            sepY += (oy / d) * 90f;
                        }
                    }

                    if (dist > en.RadioColision + 20f)
                    {
                        MoverConColision(
                            ref en.X,
                            ref en.Y,
                            (dirX * en.Velocidad + sepX) * dt,
                            (dirY * en.Velocidad + sepY) * dt,
                            en.RadioColision);
                    }
                    else if (en.CooldownAtaque <= 0f)
                    {
                        en.CooldownAtaque = en.Tipo == TipoInfestado.Bruto ? 1.25f : 0.85f;
                        if (_timerInvulnerable <= 0f)
                        {
                            float dano = en.Tipo == TipoInfestado.Bruto ? 24f : (en.Tipo == TipoInfestado.Cazador ? 14f : 10f);
                            _saludJugador = Math.Max(0f, _saludJugador - dano);
                            _timerInvulnerable = 0.35f;
                            _sacudidaCamara = Math.Max(_sacudidaCamara, 7f);

                            if (_saludJugador <= 0f)
                            {
                                _juegoTerminado = true;
                                ActualizarEstadoCursor(false);
                            }
                        }
                    }
                }
            }
        }

        private void AplicarDanoEnemigo(int indice, float dano)
        {
            if (indice < 0 || indice >= _enemigos.Count) return;

            EnemigoInfestado en = _enemigos[indice];
            en.Salud -= dano;
            en.FlashImpacto = 0.10f;

            for (int i = 0; i < 5; i++)
            {
                float ang = (float)(_rng.NextDouble() * Math.PI * 2);
                float vel = 60f + (float)_rng.NextDouble() * 140f;
                _particulas.Add(new ParticulaEfecto
                {
                    X = en.X,
                    Y = en.Y,
                    Z = 22f,
                    Vx = MathF.Cos(ang) * vel,
                    Vy = MathF.Sin(ang) * vel,
                    Vz = 45f + (float)_rng.NextDouble() * 90f,
                    Tamano = 4.2f,
                    Vida = 0.30f,
                    VidaMax = 0.30f,
                    ColorParticula = Color.FromArgb(135, 18, 28)
                });
            }

            if (en.Salud <= 0f)
            {
                _bajasTotales++;
                _puntuacion += en.Tipo == TipoInfestado.Bruto ? 350 : (en.Tipo == TipoInfestado.Cazador ? 175 : 100);
                _enemigos.RemoveAt(indice);
            }
        }

        private void GenerarChispasNeon(float x, float y, float z, int cantidad)
        {
            for (int i = 0; i < cantidad; i++)
            {
                float ang = (float)(_rng.NextDouble() * Math.PI * 2);
                float vel = 90f + (float)_rng.NextDouble() * 260f;
                _particulas.Add(new ParticulaEfecto
                {
                    X = x,
                    Y = y,
                    Z = z,
                    Vx = MathF.Cos(ang) * vel,
                    Vy = MathF.Sin(ang) * vel,
                    Vz = 40f + (float)_rng.NextDouble() * 180f,
                    Tamano = 3.8f,
                    Vida = 0.25f,
                    VidaMax = 0.25f,
                    ColorParticula = i % 2 == 0 ? ColorRojoNeon : ColorRojoIntenso
                });
            }
        }

        private void ActualizarEfectos(float dt)
        {
            for (int i = _ondasChoque.Count - 1; i >= 0; i--)
            {
                OndaChoque o = _ondasChoque[i];
                o.Vida -= dt;
                float t = 1f - Math.Clamp(o.Vida / o.VidaMax, 0f, 1f);
                o.RadioActual = 15f + (o.RadioMax - 15f) * t;
                if (o.Vida <= 0f) _ondasChoque.RemoveAt(i);
            }

            for (int i = _particulas.Count - 1; i >= 0; i--)
            {
                ParticulaEfecto p = _particulas[i];
                p.X += p.Vx * dt;
                p.Y += p.Vy * dt;
                p.Z = Math.Max(0f, p.Z + p.Vz * dt);
                p.Vz -= 320f * dt;
                p.Vida -= dt;
                if (p.Vida <= 0f) _particulas.RemoveAt(i);
            }
        }

        // =====================================================================
        // COLISIONES Y PROYECCIÓN 3D RÁPIDA
        // =====================================================================
        private void MoverConColision(ref float x, ref float y, float dx, float dy, float radio)
        {
            float nx = Math.Clamp(x + dx, 65f + radio, MapaAncho - 65f - radio);
            if (!ColisionaConEstacion(nx, y, radio))
                x = nx;

            float ny = Math.Clamp(y + dy, 65f + radio, MapaAlto - 65f - radio);
            if (!ColisionaConEstacion(x, ny, radio))
                y = ny;
        }

        private bool ColisionaConEstacion(float x, float y, float radio)
        {
            for (int i = 0; i < _estructuras.Count; i++)
            {
                if (!_estructuras[i].TieneColision) continue;
                RectangleF r = _estructuras[i].Collider;
                float closestX = Math.Clamp(x, r.Left, r.Right);
                float closestY = Math.Clamp(y, r.Top, r.Bottom);
                float dx = x - closestX;
                float dy = y - closestY;
                if (dx * dx + dy * dy < radio * radio)
                    return true;
            }
            return false;
        }

        private Vector3 MundoAEspacioCamara(Vector3 pMundo)
        {
            Vector3 rel = pMundo - _camPos;
            return new Vector3(
                Vector3.Dot(rel, _camRight),
                Vector3.Dot(rel, _camUp),
                Vector3.Dot(rel, _camForward));
        }

        private bool ProyectarPuntoCamara(Vector3 pCam, out PointF pantalla)
        {
            if (pCam.Z < 3f)
            {
                pantalla = PointF.Empty;
                return false;
            }

            float focal = (ClientSize.Height * 0.85f) * _fovFactor;
            float invZ = focal / pCam.Z;
            float sx = ClientSize.Width * 0.5f + pCam.X * invZ;
            float sy = ClientSize.Height * 0.5f - pCam.Y * invZ;
            pantalla = new PointF(sx, sy);
            return true;
        }

        private bool ProyectarMundo(float wx, float wy, float wz, out PointF pantalla, out float profundidad)
        {
            Vector3 pCam = MundoAEspacioCamara(new Vector3(wx, wy, wz));
            profundidad = pCam.Z;
            return ProyectarPuntoCamara(pCam, out pantalla);
        }

        private static float NormalizarAngulo(float ang)
        {
            while (ang > MathF.PI) ang -= MathF.PI * 2f;
            while (ang < -MathF.PI) ang += MathF.PI * 2f;
            return ang;
        }

        // =====================================================================
        // RENDERIZADO 3D FLUIDO (60 FPS, SIN WIREFRAME, CON BLOOM Y SOMBRAS)
        // =====================================================================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Renderizado rápido sin suavizado de bordes para evitar grietas sub-píxel y multiplicar FPS
            g.SmoothingMode = SmoothingMode.None;
            g.CompositingQuality = CompositingQuality.HighSpeed;

            DibujarCubiertaEstacion3D(g);
            DibujarSombrasContactoYOndas3D(g);

            _bufferTriangulos.Clear();
            EncolarEntidadesYEstructuras3D();
            _bufferTriangulos.Sort((a, b) => b.Profundidad.CompareTo(a.Profundidad));

            using (var penBloom = new Pen(Color.FromArgb(65, 255, 24, 52), 4f))
            {
                for (int i = 0; i < _bufferTriangulos.Count; i++)
                {
                    TrianguloRenderizado t = _bufferTriangulos[i];
                    PointF[] pts = { t.P1, t.P2, t.P3 };

                    if (t.Emisivo && t.Profundidad < 750f * 750f)
                    {
                        g.DrawPolygon(penBloom, pts);
                    }

                    g.FillPolygon(ObtenerBrocha(t.ColorFinal), pts);
                }
            }

            // Suavizado activado únicamente para efectos, mira y HUD
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DibujarEfectosDeCombate3D(g);
            DibujarHudTacticoRojoNeon(g);
        }

        private void DibujarCubiertaEstacion3D(Graphics g)
        {
            g.Clear(ColorFondoObsidiana);

            int horizonteY = (int)(ClientSize.Height * (0.48f + _pitchMira * 0.75f));
            int yTopGrad = Math.Max(0, horizonteY - 170);
            int yBotGrad = Math.Min(ClientSize.Height, horizonteY + 100);
            if (yBotGrad > yTopGrad + 10)
            {
                using (var grad = new LinearGradientBrush(
                    new Point(0, yTopGrad),
                    new Point(0, yBotGrad),
                    ColorFondoObsidiana,
                    Color.FromArgb(30, 9, 15)))
                {
                    g.FillRectangle(grad, 0, yTopGrad, ClientSize.Width, yBotGrad - yTopGrad);
                }
            }

            const float pasoPlaca = 160f;
            const float distMaxRender = 1750f;

            int xIni = Math.Max(0, (int)Math.Floor((_jugadorX - distMaxRender) / pasoPlaca));
            int xFin = Math.Min((int)(MapaAncho / pasoPlaca), (int)Math.Ceiling((_jugadorX + distMaxRender) / pasoPlaca));
            int yIni = Math.Max(0, (int)Math.Floor((_jugadorY - distMaxRender) / pasoPlaca));
            int yFin = Math.Min((int)(MapaAlto / pasoPlaca), (int)Math.Ceiling((_jugadorY + distMaxRender) / pasoPlaca));

            using (var penRejilla = new Pen(ColorRejillaSuelo, 1f))
            using (var penGuiaNeon = new Pen(Color.FromArgb(165, 255, 24, 52), 2f))
            {
                for (int gx = xIni; gx < xFin; gx++)
                {
                    for (int gy = yIni; gy < yFin; gy++)
                    {
                        float wx = gx * pasoPlaca;
                        float wy = gy * pasoPlaca;

                        Vector3 c0 = MundoAEspacioCamara(new Vector3(wx, wy, 0f));
                        Vector3 c1 = MundoAEspacioCamara(new Vector3(wx + pasoPlaca, wy, 0f));
                        Vector3 c2 = MundoAEspacioCamara(new Vector3(wx + pasoPlaca, wy + pasoPlaca, 0f));
                        Vector3 c3 = MundoAEspacioCamara(new Vector3(wx, wy + pasoPlaca, 0f));

                        if (c0.Z < 3f || c1.Z < 3f || c2.Z < 3f || c3.Z < 3f) continue;
                        if (c0.Z > distMaxRender) continue;

                        if (ProyectarPuntoCamara(c0, out PointF p0)
                            && ProyectarPuntoCamara(c1, out PointF p1)
                            && ProyectarPuntoCamara(c2, out PointF p2)
                            && ProyectarPuntoCamara(c3, out PointF p3))
                        {
                            float fog = Math.Clamp(1f - (c0.Z / distMaxRender), 0.16f, 1f);
                            float dxJug = (wx + pasoPlaca * 0.5f) - _jugadorX;
                            float dyJug = (wy + pasoPlaca * 0.5f) - _jugadorY;
                            float distJug2 = dxJug * dxJug + dyJug * dyJug;
                            float luzJugador = distJug2 < 240f * 240f ? (1f - MathF.Sqrt(distJug2) / 240f) * 14f : 0f;

                            Color basePlaca = ((gx + gy) & 1) == 0 ? ColorPlacaSueloA : ColorPlacaSueloB;
                            int r = Math.Clamp((int)(basePlaca.R * fog + luzJugador + (_destelloDisparo > 0f ? luzJugador * 1.4f : 0f)), 6, 255);
                            int gr = Math.Clamp((int)(basePlaca.G * fog + luzJugador * 0.25f), 8, 255);
                            int b = Math.Clamp((int)(basePlaca.B * fog + luzJugador * 0.35f), 12, 255);

                            PointF[] quad = { p0, p1, p2, p3 };
                            g.FillPolygon(ObtenerBrocha(Color.FromArgb(r, gr, b)), quad);
                            g.DrawPolygon(penRejilla, quad);

                            if (gx == 6 || gy == 6)
                            {
                                g.DrawLine(penGuiaNeon, p0, p1);
                            }
                        }
                    }
                }
            }
        }

        private void DibujarSombrasContactoYOndas3D(Graphics g)
        {
            DibujarSombraElipse3D(g, _jugadorX, _jugadorY, 21f, 150);

            foreach (EnemigoInfestado en in _enemigos)
            {
                DibujarSombraElipse3D(g, en.X, en.Y, en.RadioColision * 1.05f, 140);
            }

            foreach (GranadaLanzada3D gr in _granadasActivas)
            {
                DibujarSombraElipse3D(g, gr.X, gr.Y, 9f, 110);
            }

            foreach (OndaChoque o in _ondasChoque)
            {
                int alfa = (int)(220 * Math.Clamp(o.Vida / o.VidaMax, 0f, 1f));
                using (var penOnda = new Pen(Color.FromArgb(alfa, o.ColorOnda), 3f))
                {
                    const int segs = 20;
                    PointF? previo = null;
                    for (int s = 0; s <= segs; s++)
                    {
                        float a = (s / (float)segs) * MathF.PI * 2f;
                        float wx = o.X + MathF.Cos(a) * o.RadioActual;
                        float wy = o.Y + MathF.Sin(a) * o.RadioActual;
                        if (ProyectarMundo(wx, wy, 2f, out PointF pt, out _))
                        {
                            if (previo.HasValue) g.DrawLine(penOnda, previo.Value, pt);
                            previo = pt;
                        }
                        else
                        {
                            previo = null;
                        }
                    }
                }
            }
        }

        private void DibujarSombraElipse3D(Graphics g, float wx, float wy, float radio, int alfaMax)
        {
            const int segs = 12;
            PointF[] pts = new PointF[segs];
            for (int i = 0; i < segs; i++)
            {
                float a = (i / (float)segs) * MathF.PI * 2f;
                if (!ProyectarMundo(wx + MathF.Cos(a) * radio, wy + MathF.Sin(a) * radio, 0.5f, out pts[i], out _))
                    return;
            }
            g.FillPolygon(ObtenerBrocha(Color.FromArgb(alfaMax, 2, 3, 5)), pts);
        }

        private void EncolarEntidadesYEstructuras3D()
        {
            for (int i = 0; i < _estructuras.Count; i++)
            {
                Estructura3D est = _estructuras[i];
                float dx = est.X - _camPos.X;
                float dy = est.Y - _camPos.Y;
                if (dx * dx + dy * dy > 1750f * 1750f) continue;

                ModeloObj3D malla = est.Tipo switch
                {
                    TipoEstructura.Columna => _modeloColumnaEstacion3D,
                    TipoEstructura.MuroPerimetral => _modeloMuroPerimetral3D,
                    TipoEstructura.ReactorContencion => _modeloReactorContencion3D,
                    TipoEstructura.ArcoTecho => _modeloArcoTecho3D,
                    _ => _modeloBarricada3D
                };

                EncolarModelo3D(malla, est.X, est.Y, est.Z, est.RotZ, 0f, 0f, est.Escala, false);
            }

            float bobZ = Math.Abs(MathF.Sin(_pasoAnimacion)) * 1.6f;
            EncolarModelo3D(_jugadorAnimado3D.Modelo, _jugadorX, _jugadorY, _jugadorZ + bobZ, _anguloMira, 0f, 0f, 1.0f, false);

            float cos = MathF.Cos(_anguloMira);
            float sin = MathF.Sin(_anguloMira);
            float rightX = sin;
            float rightY = -cos;

            if (_timerAtaqueGuadana > 0f)
            {
                float progreso = 1f - (_timerAtaqueGuadana / DuracionAtaqueGuadana);
                float anguloCorte = _anguloMira - 1.25f + progreso * 2.50f;
                float gx = _jugadorX + MathF.Cos(anguloCorte) * 24f;
                float gy = _jugadorY + MathF.Sin(anguloCorte) * 24f;
                EncolarModelo3D(_modeloGuadana3D, gx, gy, 30f + bobZ, anguloCorte, 0f, 0.25f, 1.45f, false);
            }
            else
            {
                float espX = _jugadorX - cos * 9.5f - rightX * 3f;
                float espY = _jugadorY - sin * 9.5f - rightY * 3f;
                EncolarModelo3D(_modeloGuadana3D, espX, espY, 31f + bobZ, _anguloMira + MathF.PI * 0.5f, -0.95f, 0.15f, 0.92f, false);

                float distRifle = 14f - _retrocesoRifle;
                float rx = _jugadorX + cos * distRifle + rightX * 10.5f;
                float ry = _jugadorY + sin * distRifle + rightY * 10.5f;
                EncolarModelo3D(_modeloRifle3D, rx, ry, 30.5f + bobZ, _anguloMira, _pitchMira * 0.65f - _retrocesoRifle * 0.03f, 0f, 1.05f, false);
            }

            foreach (GranadaLanzada3D gr in _granadasActivas)
            {
                EncolarModelo3D(
                    _modeloGranada3D,
                    gr.X, gr.Y, gr.Z,
                    gr.RotZ * (MathF.PI / 180f),
                    gr.RotY * (MathF.PI / 180f),
                    gr.RotX * (MathF.PI / 180f),
                    1.15f,
                    false);
            }

            foreach (EnemigoInfestado en in _enemigos)
            {
                ModeloObj3D malla = en.Tipo switch
                {
                    TipoInfestado.Cazador => _modeloCazador3D,
                    TipoInfestado.Bruto => _modeloBruto3D,
                    _ => _modeloAcechador3D
                };

                float saltoZ = Math.Abs(MathF.Sin(en.FaseAnim)) * (en.Tipo == TipoInfestado.Cazador ? 4.2f : 2.0f);
                float balanceoRoll = MathF.Sin(en.FaseAnim) * 0.09f;
                EncolarModelo3D(malla, en.X, en.Y, saltoZ, en.Angulo, 0f, balanceoRoll, en.EscalaModelo, en.FlashImpacto > 0f);
            }
        }

        private void EncolarModelo3D(
            ModeloObj3D modelo,
            float wx, float wy, float wz,
            float yawRad, float pitchRad, float rollRad,
            float escala,
            bool flashBlanco)
        {
            if (modelo.Vertices.Count == 0 || modelo.Caras.Count == 0) return;

            Matrix4x4 rotLocal = Matrix4x4.CreateRotationX(rollRad)
                               * Matrix4x4.CreateRotationY(pitchRad)
                               * Matrix4x4.CreateRotationZ(yawRad);

            Vector3[] mundo = new Vector3[modelo.Vertices.Count];
            Vector3[] cam = new Vector3[modelo.Vertices.Count];
            PointF[] proy = new PointF[modelo.Vertices.Count];
            bool[] visible = new bool[modelo.Vertices.Count];

            for (int i = 0; i < modelo.Vertices.Count; i++)
            {
                Vector3 v = modelo.Vertices[i] * escala;
                v = Vector3.Transform(v, rotLocal);
                v.X += wx;
                v.Y += wy;
                v.Z += wz;
                mundo[i] = v;

                Vector3 c = MundoAEspacioCamara(v);
                cam[i] = c;
                visible[i] = ProyectarPuntoCamara(c, out proy[i]);
            }

            Vector3 dirLuz = Vector3.Normalize(new Vector3(-0.35f, 0.25f, 0.88f));
            Vector3 posLuzDisparo = new Vector3(_jugadorX + MathF.Cos(_anguloMira) * 28f, _jugadorY + MathF.Sin(_anguloMira) * 28f, 34f);

            for (int i = 0; i < modelo.Caras.Count; i++)
            {
                CaraTriangular3D c = modelo.Caras[i];
                if (!visible[c.A] || !visible[c.B] || !visible[c.C]) continue;

                Vector3 vA = mundo[c.A];
                Vector3 vB = mundo[c.B];
                Vector3 vC = mundo[c.C];

                Vector3 normal = Vector3.Cross(vB - vA, vC - vA);
                float len = normal.Length();
                if (len < 0.0001f) continue;
                normal /= len;

                Vector3 centroMundo = (vA + vB + vC) / 3f;
                Vector3 vecVista = _camPos - centroMundo;
                float distVista = vecVista.Length();
                if (distVista < 0.001f) continue;
                Vector3 dirVista = vecVista / distVista;

                if (Vector3.Dot(normal, dirVista) <= 0f) continue;

                Color colorFinal;
                if (flashBlanco)
                {
                    colorFinal = Color.FromArgb(245, 225, 225);
                }
                else if (c.Emisivo || c.Material == TipoMaterial3D.EmisivoNeon)
                {
                    colorFinal = c.ColorBase;
                }
                else
                {
                    float brilloEspecular = c.Material switch
                    {
                        TipoMaterial3D.MetalTitanio => 28f,
                        TipoMaterial3D.QuitinaHumeda => 36f,
                        TipoMaterial3D.BlindajeCarbono => 18f,
                        TipoMaterial3D.CarneVisceral => 20f,
                        _ => 10f
                    };
                    float fuerzaEspecular = c.Material switch
                    {
                        TipoMaterial3D.MetalTitanio => 0.42f,
                        TipoMaterial3D.QuitinaHumeda => 0.48f,
                        TipoMaterial3D.BlindajeCarbono => 0.26f,
                        TipoMaterial3D.CarneVisceral => 0.22f,
                        _ => 0.12f
                    };

                    float ndotl = Math.Max(0f, Vector3.Dot(normal, dirLuz));
                    Vector3 halfVec = Vector3.Normalize(dirLuz + dirVista);
                    float spec = MathF.Pow(Math.Max(0f, Vector3.Dot(normal, halfVec)), brilloEspecular) * fuerzaEspecular;
                    float rim = MathF.Pow(1f - Math.Max(0f, Vector3.Dot(normal, dirVista)), 3.2f) * 0.26f;

                    float luzDinamica = 0f;
                    if (_destelloDisparo > 0f)
                    {
                        float dLuz = Vector3.Distance(centroMundo, posLuzDisparo);
                        if (dLuz < 130f)
                        {
                            luzDinamica = (1f - dLuz / 130f) * 0.45f;
                        }
                    }

                    float fog = Math.Clamp(1f - (distVista / 1850f), 0.22f, 1f);
                    float difusa = (0.48f + 0.52f * ndotl) * fog;

                    int r = Math.Clamp((int)(c.ColorBase.R * difusa + (spec * 210f + (rim + luzDinamica) * 235f) * fog), 0, 255);
                    int g = Math.Clamp((int)(c.ColorBase.G * difusa + (spec * 215f + (rim + luzDinamica) * 35f) * fog), 0, 255);
                    int b = Math.Clamp((int)(c.ColorBase.B * difusa + (spec * 230f + (rim + luzDinamica) * 55f) * fog), 0, 255);
                    colorFinal = Color.FromArgb(r, g, b);
                }

                Vector3 centroCam = (cam[c.A] + cam[c.B] + cam[c.C]) / 3f;
                float prof = centroCam.LengthSquared();

                _bufferTriangulos.Add(new TrianguloRenderizado
                {
                    P1 = proy[c.A],
                    P2 = proy[c.B],
                    P3 = proy[c.C],
                    Profundidad = prof,
                    ColorFinal = colorFinal,
                    Emisivo = c.Emisivo
                });
            }
        }

        private void DibujarEfectosDeCombate3D(Graphics g)
        {
            using (var penCola = new Pen(Color.FromArgb(165, ColorRojoNeon), 5f))
            using (var penNucCola = new Pen(Color.FromArgb(230, 255, 160, 175), 2f))
            using (var brochaNuc = new SolidBrush(Color.FromArgb(255, 210, 220)))
            {
                foreach (ProyectilPlasma p in _proyectiles)
                {
                    if (ProyectarMundo(p.X, p.Y, p.Z, out PointF cabeza, out float prof)
                        && ProyectarMundo(p.X - p.Vx * 0.028f, p.Y - p.Vy * 0.028f, p.Z - p.Vz * 0.028f, out PointF cola, out _))
                    {
                        g.DrawLine(penCola, cola, cabeza);
                        g.DrawLine(penNucCola, cola, cabeza);
                        float r = Math.Clamp(1200f / Math.Max(40f, prof), 3f, 9f);
                        g.FillEllipse(brochaNuc, cabeza.X - r * 0.5f, cabeza.Y - r * 0.5f, r, r);
                    }
                }
            }

            foreach (ParticulaEfecto part in _particulas)
            {
                if (ProyectarMundo(part.X, part.Y, part.Z, out PointF pt, out float prof))
                {
                    int alfa = (int)(255 * Math.Clamp(part.Vida / part.VidaMax, 0f, 1f));
                    float tam = Math.Clamp((part.Tamano * 450f) / Math.Max(40f, prof), 2f, 12f);
                    g.FillEllipse(ObtenerBrocha(Color.FromArgb(alfa, part.ColorParticula)), pt.X - tam * 0.5f, pt.Y - tam * 0.5f, tam, tam);
                }
            }

            foreach (EnemigoInfestado en in _enemigos)
            {
                if (en.Salud >= en.SaludMax) continue;
                float alturaBarra = en.Tipo == TipoInfestado.Bruto ? 76f : 54f;
                if (ProyectarMundo(en.X, en.Y, alturaBarra, out PointF top, out float prof) && prof < 1100f)
                {
                    float w = Math.Clamp((en.Tipo == TipoInfestado.Bruto ? 28000f : 19000f) / Math.Max(80f, prof), 24f, 75f);
                    float pct = Math.Clamp(en.Salud / en.SaludMax, 0f, 1f);
                    g.FillRectangle(ObtenerBrocha(Color.FromArgb(180, 10, 12, 16)), top.X - w * 0.5f, top.Y, w, 4f);
                    g.FillRectangle(ObtenerBrocha(Color.FromArgb(220, 185, 32, 48)), top.X - w * 0.5f, top.Y, w * pct, 4f);
                }
            }

            int cx = ClientSize.Width / 2;
            int cy = ClientSize.Height / 2;
            using (var penMira = new Pen(ColorRojoNeon, 1.8f))
            {
                g.DrawEllipse(penMira, cx - 12, cy - 12, 24, 24);
                g.DrawLine(penMira, cx - 18, cy, cx - 7, cy);
                g.DrawLine(penMira, cx + 7, cy, cx + 18, cy);
                g.DrawLine(penMira, cx, cy - 18, cx, cy - 7);
                g.DrawLine(penMira, cx, cy + 7, cx, cy + 18);
                g.FillEllipse(Brushes.Red, cx - 2, cy - 2, 4, 4);
            }
        }

        private void DibujarHudTacticoRojoNeon(Graphics g)
        {
            SolidBrush brochaPanel = ObtenerBrocha(ColorPanelHud);
            SolidBrush brochaTexto = ObtenerBrocha(Color.FromArgb(240, 240, 245));
            SolidBrush brochaNeon = ObtenerBrocha(ColorRojoNeon);
            SolidBrush brochaEnergia = ObtenerBrocha(ColorRojoIntenso);

            using (var penBorde = new Pen(ColorRojoNeon, 1.6f))
            using (var fuenteTitulo = new Font("Consolas", 10f, FontStyle.Bold))
            using (var fuenteDato = new Font("Consolas", 9f, FontStyle.Regular))
            {
                Rectangle panelSup = new Rectangle(18, 18, 330, 116);
                g.FillRectangle(brochaPanel, panelSup);
                g.DrawRectangle(penBorde, panelSup);

                g.DrawString("CYBER-NINJA // MODO 3RA PERSONA", fuenteTitulo, brochaNeon, 30, 26);
                g.DrawString($"INTEGRIDAD RIG: {(int)_saludJugador}%", fuenteDato, brochaTexto, 30, 48);
                g.FillRectangle(Brushes.Black, 30, 66, 300, 10);
                g.FillRectangle(brochaNeon, 30, 66, 300f * (_saludJugador / SaludMaxima), 10);

                g.DrawString($"PROPULSORES [F]: {(int)_energiaDash}%", fuenteDato, brochaTexto, 30, 82);
                g.FillRectangle(Brushes.Black, 30, 100, 300, 7);
                g.FillRectangle(brochaEnergia, 30, 100, 300f * (_energiaDash / 100f), 7);

                Rectangle panelDer = new Rectangle(ClientSize.Width - 275, 18, 257, 86);
                g.FillRectangle(brochaPanel, panelDer);
                g.DrawRectangle(penBorde, panelDer);

                g.DrawString($"OLEADA INFESTADA: {_oleadaActual:D2}", fuenteTitulo, brochaNeon, panelDer.X + 14, 26);
                g.DrawString($"AMENAZAS ACTIVAS: {_enemigos.Count}", fuenteDato, brochaTexto, panelDer.X + 14, 50);
                g.DrawString($"PUNTUACIÓN: {_puntuacion:D6}", fuenteDato, brochaTexto, panelDer.X + 14, 70);

                int radarSize = 148;
                Rectangle panelRadar = new Rectangle(18, ClientSize.Height - radarSize - 18, radarSize, radarSize);
                g.FillRectangle(brochaPanel, panelRadar);
                g.DrawRectangle(penBorde, panelRadar);

                float rCx = panelRadar.X + radarSize * 0.5f;
                float rCy = panelRadar.Y + radarSize * 0.5f;
                using (var penGrid = new Pen(Color.FromArgb(65, 255, 24, 52), 1f))
                {
                    g.DrawEllipse(penGrid, panelRadar.X + 16, panelRadar.Y + 16, radarSize - 32, radarSize - 32);
                    g.DrawLine(penGrid, rCx, panelRadar.Y + 8, rCx, panelRadar.Bottom - 8);
                    g.DrawLine(penGrid, panelRadar.X + 8, rCy, panelRadar.Right - 8, rCy);
                }

                float escalaRadar = (radarSize * 0.44f) / 900f;
                float cosR = MathF.Cos(-_anguloMira + MathF.PI * 0.5f);
                float sinR = MathF.Sin(-_anguloMira + MathF.PI * 0.5f);

                foreach (EnemigoInfestado en in _enemigos)
                {
                    float dx = (en.X - _jugadorX) * escalaRadar;
                    float dy = (en.Y - _jugadorY) * escalaRadar;
                    float rx = rCx + (dx * cosR - dy * sinR);
                    float ry = rCy - (dx * sinR + dy * cosR);

                    if (panelRadar.Contains((int)rx, (int)ry))
                    {
                        float dot = en.Tipo == TipoInfestado.Bruto ? 6f : 4f;
                        g.FillEllipse(brochaNeon, rx - dot * 0.5f, ry - dot * 0.5f, dot, dot);
                    }
                }
                g.FillEllipse(Brushes.White, rCx - 3f, rCy - 3f, 6f, 6f);

                Rectangle panelArsenal = new Rectangle(ClientSize.Width - 385, ClientSize.Height - 118, 367, 100);
                g.FillRectangle(brochaPanel, panelArsenal);
                g.DrawRectangle(penBorde, panelArsenal);

                string estadoRifle = _timerRecarga > 0f ? "RECARGANDO..." : $"{_municionActual:D2} / {MunicionMaxima}";
                string estadoGuadana = _cooldownGuadana > 0f ? $"ENFRIANDO ({_cooldownGuadana:0.0}s)" : "LISTA";
                string estadoGranada = $"{_granadasDisponibles}/3 CARGAS";

                g.DrawString($"[CLIC IZQ] BULLPUP PLASMA: {estadoRifle}", fuenteDato, brochaTexto, panelArsenal.X + 12, panelArsenal.Y + 12);
                g.DrawString($"[Q] GUADAÑA 'SEGADORA':   {estadoGuadana}", fuenteDato, brochaNeon, panelArsenal.X + 12, panelArsenal.Y + 34);
                g.DrawString($"[3] GRANADA ESFÉRICA:     {estadoGranada}", fuenteDato, brochaTexto, panelArsenal.X + 12, panelArsenal.Y + 56);
                g.DrawString("[WASD] MOVER  [MOUSE] GIRAR  [ESC] PAUSA", fuenteDato, Brushes.Gray, panelArsenal.X + 12, panelArsenal.Y + 78);

                if (_juegoPausado || _juegoTerminado)
                {
                    using (var fuenteGrande = new Font("Consolas", 20f, FontStyle.Bold))
                    {
                        g.FillRectangle(ObtenerBrocha(Color.FromArgb(185, 6, 8, 12)), ClientRectangle);
                        string titulo = _juegoTerminado ? "TRAJE CYBER-NINJA CAÍDO" : "SIMULACIÓN EN PAUSA (CURSOR LIBRE)";
                        string sub = _juegoTerminado
                            ? $"OLEADA: {_oleadaActual}  |  BAJAS: {_bajasTotales}  |  PULSA [ENTER] PARA REINICIAR"
                            : "PULSA [ESC] O [P] PARA VOLVER AL COMBATE";

                        SizeF s1 = g.MeasureString(titulo, fuenteGrande);
                        SizeF s2 = g.MeasureString(sub, fuenteTitulo);
                        g.DrawString(titulo, fuenteGrande, brochaNeon, (ClientSize.Width - s1.Width) * 0.5f, ClientSize.Height * 0.44f);
                        g.DrawString(sub, fuenteTitulo, brochaTexto, (ClientSize.Width - s2.Width) * 0.5f, ClientSize.Height * 0.52f);
                    }
                }
            }
        }
        private void AbrirEditorEstacionForms()
        {
            _juegoPausado = true;
            ActualizarEstadoCursor(false);

            using (var editor = new FormSelectorEstacion(_temaEstacionActual, _colorNeonEstacion ?? ColorRojoNeon))
            {
                if (editor.ShowDialog(this) == DialogResult.OK)
                {
                    _temaEstacionActual = editor.TemaSeleccionado;
                    if (editor.ColorNeonPersonalizado.HasValue)
                        _colorNeonEstacion = editor.ColorNeonPersonalizado;

                    _modeloBarricada3D = CargarObjEscalado(editor.RutaObjBarricada, 36f, 92f, 36f)
                                         ?? EstructurasModel3D.CrearBarricadaTactica(_temaEstacionActual, _colorNeonEstacion);

                    _modeloColumnaEstacion3D = CargarObjEscalado(editor.RutaObjColumna, 68f, 68f, 186f)
                                               ?? EstructurasModel3D.CrearColumnaEstacion(_temaEstacionActual, _colorNeonEstacion);

                    _modeloReactorContencion3D = CargarObjEscalado(editor.RutaObjReactor, 70f, 70f, 152f)
                                                 ?? EstructurasModel3D.CrearReactorContencion(_temaEstacionActual, _colorNeonEstacion);

                    _modeloMuroPerimetral3D = EstructurasModel3D.CrearMuroPerimetral(_temaEstacionActual, _colorNeonEstacion);
                    _modeloArcoTecho3D = EstructurasModel3D.CrearArcoTechoEstacion(_temaEstacionActual, _colorNeonEstacion);
                }
            }

            _juegoPausado = false;
            ActualizarEstadoCursor(true);
        }

        private ModeloObj3D? CargarObjEscalado(string? ruta, float anchoX, float largoY, float altoZ)
        {
            if (string.IsNullOrWhiteSpace(ruta)) return null;
            ModeloObj3D? m = ModeloObj3D.CargarDesdeArchivo(ruta, Color.FromArgb(46, 54, 68), normalizarEscala: true);
            if (m == null) return null;

            for (int i = 0; i < m.Vertices.Count; i++)
            {
                Vector3 v = m.Vertices[i];
                m.Vertices[i] = new Vector3(v.X * anchoX, v.Y * largoY, v.Z * altoZ);
            }
            return m;
        }
    }
}