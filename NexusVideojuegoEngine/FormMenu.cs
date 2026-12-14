using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using NexusVideojuegoEngine.Models;

namespace NexusVideojuegoEngine
{
    public partial class FormMenu : Form
    {
        private sealed class PerfilOperadorLocal
        {
            public string Operador { get; set; } = string.Empty;
            public List<PartidaCompletaDTO> Partidas { get; set; } = new();
        }

        private sealed class DatosGuardadoLocal
        {
            public Dictionary<string, PerfilOperadorLocal> Perfiles { get; set; } = new(StringComparer.OrdinalIgnoreCase);
            public int SiguienteIdPartida { get; set; } = 1;
        }

        private sealed class OpcionesJuegoLocal
        {
            public bool AudioMenuActivo { get; set; } = true;
            public int IntensidadFlash { get; set; } = 190;
        }

        private static readonly string RutaGuardadoLocal = Path.Combine(AppContext.BaseDirectory, "saves_protocolo_rig.json");
        private static readonly string RutaOpcionesLocal = Path.Combine(AppContext.BaseDirectory, "config_protocolo_rig.json");

        // Panel 1: Acceso de Operador
        private Panel pnlHudLogin = null!;
        private Label lblEtiquetaSistema = null!;
        private Label lblTituloJuego = null!;
        private Label lblSubtituloOperador = null!;
        private TextBox txtOperador = null!;
        private Button btnSincronizar = null!;
        private Button btnPurgar = null!;
        private Label lblEstadoConexion = null!;

        // Panel 2: Submenú Principal de Partidas
        private Panel pnlSubMenuPartidas = null!;
        private Label lblHeaderOperador = null!;
        private Label lblEstadoRanura = null!;
        private DataGridView dgvPartidas = null!;
        private Button btnNuevaPartida = null!;
        private Button btnContinuarPartida = null!;
        private Button btnGuardarPartida = null!;
        private Button btnCooperativo = null!;
        private Button btnExplorarRealidades = null!;
        private Button btnOpciones = null!;
        private Button btnEliminarRanura = null!;
        private Button btnCerrarSesion = null!;

        private Button btnCerrar = null!;
        private Label lblPulsoSeñal = null!;

        // Audio ambiental del menú
        private AudioMenuOrbital? _audioMenu;
        private OpcionesJuegoLocal _opciones = new();

        // Movimiento ligero con Timer
        private System.Windows.Forms.Timer _timerTelemetria = null!;
        private int _tickAnim = 0;

        // Destello tipo flash de cámara al cambiar de pantalla
        private System.Windows.Forms.Timer? _tmrFlashEntrada;
        private int _alfaFlashEntrada = 0;

        // Estado del operador autenticado
        private int _idJugadorActual = 0;
        private string _nombreOperadorActual = string.Empty;

        // Arrastre de ventana sin bordes
        private bool arrastrando = false;
        private Point puntoInicioArrastre = Point.Empty;

        public FormMenu()
        {
            InitializeComponent();
            _opciones = CargarOpcionesLocales();
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;

                    if (this.AcceptButton != null)
                    {
                        this.AcceptButton.PerformClick();
                        return;
                    }

                    void PulsarBotonPrincipal(Control.ControlCollection controles)
                    {
                        foreach (Control c in controles)
                        {
                            if (c is Button btn && btn.Enabled && btn.Visible &&
                               (btn.Text.Contains("ACCEDER", StringComparison.OrdinalIgnoreCase) ||
                                btn.Text.Contains("INICIAR", StringComparison.OrdinalIgnoreCase) ||
                                btn.Text.Contains("DESPLEGAR", StringComparison.OrdinalIgnoreCase) ||
                                btn.Text.Contains("JUGAR", StringComparison.OrdinalIgnoreCase) ||
                                btn.Text.Contains("EXPEDICIÓN", StringComparison.OrdinalIgnoreCase) ||
                                btn.Text.Contains("CONTINUAR", StringComparison.OrdinalIgnoreCase)))
                            {
                                btn.PerformClick();
                                return;
                            }
                            if (c.HasChildren)
                                PulsarBotonPrincipal(c.Controls);
                        }
                    }

                    PulsarBotonPrincipal(this.Controls);
                }
            };
            ConstruirInterfazSciFi();
        }

        private OpcionesJuegoLocal CargarOpcionesLocales()
        {
            try
            {
                if (!File.Exists(RutaOpcionesLocal))
                    return new OpcionesJuegoLocal();

                string json = File.ReadAllText(RutaOpcionesLocal);
                return JsonSerializer.Deserialize<OpcionesJuegoLocal>(json) ?? new OpcionesJuegoLocal();
            }
            catch
            {
                return new OpcionesJuegoLocal();
            }
        }

        private void GuardarOpcionesLocales()
        {
            try
            {
                var opciones = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(RutaOpcionesLocal, JsonSerializer.Serialize(_opciones, opciones));
            }
            catch
            {
            }
        }

        private DatosGuardadoLocal CargarDatosLocales()
        {
            try
            {
                if (!File.Exists(RutaGuardadoLocal))
                    return new DatosGuardadoLocal();

                string json = File.ReadAllText(RutaGuardadoLocal);
                return JsonSerializer.Deserialize<DatosGuardadoLocal>(json) ?? new DatosGuardadoLocal();
            }
            catch
            {
                return new DatosGuardadoLocal();
            }
        }

        private void GuardarDatosLocales(DatosGuardadoLocal datos)
        {
            try
            {
                var opciones = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(RutaGuardadoLocal, JsonSerializer.Serialize(datos, opciones));
            }
            catch
            {
            }
        }

        private void AsegurarAudioMenuActivo()
        {
            if (!_opciones.AudioMenuActivo)
            {
                DetenerAudioMenu();
                return;
            }

            _audioMenu ??= new AudioMenuOrbital();
            _audioMenu.IniciarSuave(segundosDuracion: 20);
        }

        private void DetenerAudioMenu()
        {
            try { _audioMenu?.Detener(); } catch { }
        }

        private void InicializarTimerFlash()
        {
            _tmrFlashEntrada = new System.Windows.Forms.Timer { Interval = 25 };
            _tmrFlashEntrada.Tick += (s, e) =>
            {
                _alfaFlashEntrada -= 55;
                if (_alfaFlashEntrada <= 0)
                {
                    _alfaFlashEntrada = 0;
                    _tmrFlashEntrada.Stop();
                }
                this.Invalidate();
            };
        }

        public void DispararFlashCamara(int intensidadInicial = 200)
        {
            if (_opciones.IntensidadFlash <= 0) return;

            int valor = intensidadInicial == 200 ? _opciones.IntensidadFlash : intensidadInicial;
            _alfaFlashEntrada = Math.Clamp(valor, 0, 255);
            if (_tmrFlashEntrada == null)
                InicializarTimerFlash();

            _tmrFlashEntrada!.Start();
            this.Invalidate();
        }

        private void ConstruirInterfazSciFi()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = false;
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(8, 13, 20);

            foreach (Control c in this.Controls)
                c.Visible = false;

            Image? fondo = GestorRecursos.CargarImagen("bg_menu_aegis.jpg")
                           ?? GestorRecursos.CargarImagen("bg_menu_aegis.png");
            if (fondo != null)
            {
                this.BackgroundImage = fondo;
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            lblPulsoSeñal = new Label
            {
                Text = "[|  ] SEÑAL AEGIS-7",
                Font = new Font("Consolas", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 220),
                BackColor = Color.FromArgb(235, 10, 16, 24),
                AutoSize = true,
                Location = new Point(Math.Max(10, this.ClientSize.Width - 235), 11)
            };
            this.Controls.Add(lblPulsoSeñal);

            btnCerrar = new Button
            {
                Text = "[X]",
                Size = new Size(46, 28),
                Location = new Point(this.ClientSize.Width - 54, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 15, 20),
                ForeColor = Color.FromArgb(255, 85, 95),
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(140, 25, 35);
            btnCerrar.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnCerrar);

            ConstruirPanelLogin();
            ConstruirPanelSubMenuPartidas();
            InicializarTimerFlash();

            _audioMenu = new AudioMenuOrbital();
            this.Shown += (s, e) => AsegurarAudioMenuActivo();

            _timerTelemetria = new System.Windows.Forms.Timer { Interval = 200 };
            _timerTelemetria.Tick += (s, e) =>
            {
                _tickAnim = (_tickAnim + 1) % 3;
                string barras = new string('|', _tickAnim + 1);
                lblPulsoSeñal.ForeColor = (_tickAnim == 0)
                    ? Color.FromArgb(0, 240, 220)
                    : Color.FromArgb(120, 255, 235);
                lblPulsoSeñal.Text = $"[{barras,-3}] SEÑAL AEGIS-7";
            };
            _timerTelemetria.Start();

            this.Paint += FormMenu_Paint;
            this.Resize += (s, e) => CentrarPaneles();
            this.FormClosing += (s, e) =>
            {
                if (_timerTelemetria != null)
                {
                    _timerTelemetria.Stop();
                    _timerTelemetria.Dispose();
                }
                if (_tmrFlashEntrada != null)
                {
                    _tmrFlashEntrada.Stop();
                    _tmrFlashEntrada.Dispose();
                    _tmrFlashEntrada = null;
                }
                if (_audioMenu != null)
                {
                    _audioMenu.Dispose();
                    _audioMenu = null;
                }
            };
            this.MouseDown += (s, e) => { arrastrando = true; puntoInicioArrastre = new Point(e.X, e.Y); };
            this.MouseMove += (s, e) =>
            {
                if (arrastrando)
                {
                    Point p = PointToScreen(e.Location);
                    this.Location = new Point(p.X - puntoInicioArrastre.X, p.Y - puntoInicioArrastre.Y);
                }
            };
            this.MouseUp += (s, e) => { arrastrando = false; };

            CentrarPaneles();
        }

        private void CentrarPaneles()
        {
            if (btnCerrar != null)
                btnCerrar.Location = new Point(Math.Max(0, this.ClientSize.Width - 54), 4);

            if (lblPulsoSeñal != null)
                lblPulsoSeñal.Location = new Point(Math.Max(10, this.ClientSize.Width - 235), 11);

            if (pnlHudLogin != null)
                pnlHudLogin.Location = new Point(
                    Math.Max(0, (this.ClientSize.Width - pnlHudLogin.Width) / 2),
                    Math.Max(44, (this.ClientSize.Height - pnlHudLogin.Height) / 2 + 8));

            if (pnlSubMenuPartidas != null)
                pnlSubMenuPartidas.Location = new Point(
                    Math.Max(0, (this.ClientSize.Width - pnlSubMenuPartidas.Width) / 2),
                    Math.Max(44, (this.ClientSize.Height - pnlSubMenuPartidas.Height) / 2 + 8));
        }

        private void ConstruirPanelLogin()
        {
            pnlHudLogin = new Panel
            {
                Size = new Size(640, 355),
                Location = new Point((this.ClientSize.Width - 640) / 2, (this.ClientSize.Height - 355) / 2 + 8),
                BackColor = Color.FromArgb(225, 11, 18, 28)
            };
            pnlHudLogin.Paint += (s, e) =>
            {
                DibujarMarcoTactico(e.Graphics, pnlHudLogin.Width, pnlHudLogin.Height);
                using Pen penDiv = new Pen(Color.FromArgb(75, 0, 230, 210), 1);
                e.Graphics.DrawLine(penDiv, 40, 94, pnlHudLogin.Width - 40, 94);
            };
            this.Controls.Add(pnlHudLogin);

            lblEtiquetaSistema = new Label
            {
                Text = "NEXUS-09 // TERMINAL DE ACCESO",
                Font = new Font("Consolas", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 185, 195),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(580, 20),
                Location = new Point(30, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHudLogin.Controls.Add(lblEtiquetaSistema);

            lblTituloJuego = new Label
            {
                Text = "DEAD SIGNAL: PROTOCOLO RIG",
                Font = new Font("Consolas", 21F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 220),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(580, 44),
                Location = new Point(30, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHudLogin.Controls.Add(lblTituloJuego);

            lblSubtituloOperador = new Label
            {
                Text = "ID DE OPERADOR:",
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(175, 220, 225),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(55, 112)
            };
            pnlHudLogin.Controls.Add(lblSubtituloOperador);

            txtOperador = new TextBox
            {
                Text = "QA_VANCE",
                Font = new Font("Consolas", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 210),
                BackColor = Color.FromArgb(14, 24, 36),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(530, 38),
                Location = new Point(55, 138),
                CharacterCasing = CharacterCasing.Upper
            };
            pnlHudLogin.Controls.Add(txtOperador);

            btnSincronizar = CrearBotonHUD(
                "ACCEDER AL RIG",
                new Point(55, 204),
                new Size(280, 48),
                Color.FromArgb(0, 245, 215),
                Color.FromArgb(15, 48, 52),
                Color.FromArgb(24, 76, 82));
            btnSincronizar.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            btnSincronizar.Click += BtnSincronizar_Click;
            pnlHudLogin.Controls.Add(btnSincronizar);

            btnPurgar = CrearBotonHUD(
                "BORRAR PERFIL",
                new Point(350, 204),
                new Size(235, 48),
                Color.FromArgb(255, 95, 105),
                Color.FromArgb(44, 17, 22),
                Color.FromArgb(85, 24, 32));
            btnPurgar.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            btnPurgar.Click += BtnPurgar_Click;
            pnlHudLogin.Controls.Add(btnPurgar);

            lblEstadoConexion = new Label
            {
                Text = "ENLACE LISTO // IDENTIFIQUE SU RIG PARA CONTINUAR",
                Font = new Font("Consolas", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(135, 175, 185),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(530, 26),
                Location = new Point(55, 282),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHudLogin.Controls.Add(lblEstadoConexion);
        }

        private void ConstruirPanelSubMenuPartidas()
        {
            pnlSubMenuPartidas = new Panel
            {
                Size = new Size(1020, 610),
                Location = new Point((this.ClientSize.Width - 1020) / 2, 48),
                BackColor = Color.FromArgb(235, 10, 17, 27),
                Visible = false
            };
            pnlSubMenuPartidas.Paint += (s, e) =>
            {
                DibujarMarcoTactico(e.Graphics, pnlSubMenuPartidas.Width, pnlSubMenuPartidas.Height);
                using Pen penDiv = new Pen(Color.FromArgb(85, 0, 230, 210), 1);
                e.Graphics.DrawLine(penDiv, 30, 80, pnlSubMenuPartidas.Width - 30, 80);
                e.Graphics.DrawLine(penDiv, 30, 386, pnlSubMenuPartidas.Width - 30, 386);
            };
            this.Controls.Add(pnlSubMenuPartidas);

            lblHeaderOperador = new Label
            {
                Text = "OPERADOR ACTIVO // REGISTRO DE DESPLIEGUES",
                Font = new Font("Consolas", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 220),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(30, 16)
            };
            pnlSubMenuPartidas.Controls.Add(lblHeaderOperador);

            Label lblSub = new Label
            {
                Text = "CARGUE O GUARDE UNA RANURA, EXPLORE REALIDADES O INICIE UNA OPERACIÓN:",
                Font = new Font("Consolas", 9.8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(165, 205, 215),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(30, 48)
            };
            pnlSubMenuPartidas.Controls.Add(lblSub);

            dgvPartidas = new DataGridView
            {
                Location = new Point(30, 92),
                Size = new Size(960, 244),
                BackgroundColor = Color.FromArgb(12, 19, 29),
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                RowTemplate = { Height = 32 },
                ColumnHeadersHeight = 36,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(26, 58, 68)
            };
            dgvPartidas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(16, 40, 50);
            dgvPartidas.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 245, 220);
            dgvPartidas.ColumnHeadersDefaultCellStyle.Font = new Font("Consolas", 10F, FontStyle.Bold);
            dgvPartidas.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvPartidas.DefaultCellStyle.BackColor = Color.FromArgb(14, 23, 35);
            dgvPartidas.DefaultCellStyle.ForeColor = Color.FromArgb(220, 240, 245);
            dgvPartidas.DefaultCellStyle.Font = new Font("Consolas", 9.8F, FontStyle.Regular);
            dgvPartidas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 95, 105);
            dgvPartidas.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvPartidas.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvPartidas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(18, 29, 43);
            dgvPartidas.SelectionChanged += (s, e) => ActualizarResumenRanura();
            pnlSubMenuPartidas.Controls.Add(dgvPartidas);

            lblEstadoRanura = new Label
            {
                Text = "ESTADO: SIN RANURAS GUARDADAS // CARGUE UNA PARTIDA O INICIE UNA NUEVA OPERACIÓN",
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(135, 185, 195),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(960, 26),
                Location = new Point(30, 346),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlSubMenuPartidas.Controls.Add(lblEstadoRanura);

            // Fila 1: Cargar, Guardar y Nueva Operación
            btnContinuarPartida = CrearBotonHUD(
                "CARGAR PARTIDA [LOAD]",
                new Point(30, 402),
                new Size(310, 48),
                Color.FromArgb(0, 255, 175),
                Color.FromArgb(14, 48, 38),
                Color.FromArgb(22, 76, 60));
            btnContinuarPartida.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnContinuarPartida.Click += BtnContinuarPartida_Click;
            pnlSubMenuPartidas.Controls.Add(btnContinuarPartida);

            btnGuardarPartida = CrearBotonHUD(
                "GUARDAR PARTIDA [SAVE]",
                new Point(355, 402),
                new Size(310, 48),
                Color.FromArgb(90, 215, 255),
                Color.FromArgb(14, 36, 52),
                Color.FromArgb(22, 58, 82));
            btnGuardarPartida.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnGuardarPartida.Click += BtnGuardarPartida_Click;
            pnlSubMenuPartidas.Controls.Add(btnGuardarPartida);

            btnNuevaPartida = CrearBotonHUD(
                "NUEVA OPERACIÓN [NEW]",
                new Point(680, 402),
                new Size(310, 48),
                Color.FromArgb(0, 240, 220),
                Color.FromArgb(14, 42, 52),
                Color.FromArgb(24, 68, 82));
            btnNuevaPartida.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnNuevaPartida.Click += BtnNuevaPartida_Click;
            pnlSubMenuPartidas.Controls.Add(btnNuevaPartida);

            // Fila 2: Cooperativo, Explorar Realidades y Opciones
            btnCooperativo = CrearBotonHUD(
                "COOPERATIVO [CO-OP]",
                new Point(30, 464),
                new Size(310, 46),
                Color.FromArgb(165, 255, 120),
                Color.FromArgb(24, 44, 18),
                Color.FromArgb(40, 72, 28));
            btnCooperativo.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnCooperativo.Click += BtnCooperativo_Click;
            pnlSubMenuPartidas.Controls.Add(btnCooperativo);

            btnExplorarRealidades = CrearBotonHUD(
                "EXPLORAR REALIDADES",
                new Point(355, 464),
                new Size(310, 46),
                Color.FromArgb(215, 130, 255),
                Color.FromArgb(36, 18, 52),
                Color.FromArgb(62, 30, 86));
            btnExplorarRealidades.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnExplorarRealidades.Click += BtnExplorarRealidades_Click;
            pnlSubMenuPartidas.Controls.Add(btnExplorarRealidades);

            btnOpciones = CrearBotonHUD(
                "OPCIONES [CFG]",
                new Point(680, 464),
                new Size(310, 46),
                Color.FromArgb(255, 190, 55),
                Color.FromArgb(45, 34, 14),
                Color.FromArgb(78, 58, 22));
            btnOpciones.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnOpciones.Click += BtnOpciones_Click;
            pnlSubMenuPartidas.Controls.Add(btnOpciones);

            // Fila 3: Gestión de ranura y operador
            btnEliminarRanura = CrearBotonHUD(
                "ELIMINAR RANURA [DEL]",
                new Point(30, 524),
                new Size(472, 44),
                Color.FromArgb(255, 95, 105),
                Color.FromArgb(44, 17, 22),
                Color.FromArgb(85, 24, 32));
            btnEliminarRanura.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnEliminarRanura.Click += BtnEliminarRanura_Click;
            pnlSubMenuPartidas.Controls.Add(btnEliminarRanura);

            btnCerrarSesion = CrearBotonHUD(
                "CAMBIAR OPERADOR",
                new Point(518, 524),
                new Size(472, 44),
                Color.FromArgb(175, 205, 215),
                Color.FromArgb(22, 30, 40),
                Color.FromArgb(38, 52, 68));
            btnCerrarSesion.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnCerrarSesion.Click += (s, e) =>
            {
                pnlSubMenuPartidas.Visible = false;
                pnlHudLogin.Visible = true;
                CentrarPaneles();
                AsegurarAudioMenuActivo();
            };
            pnlSubMenuPartidas.Controls.Add(btnCerrarSesion);
        }

        private void ConfigurarEstadoBotonAccion(Button btn, bool habilitado, Color colorActivo, Color fondoActivo)
        {
            btn.Enabled = habilitado;
            if (habilitado)
            {
                btn.ForeColor = colorActivo;
                btn.BackColor = fondoActivo;
                btn.FlatAppearance.BorderColor = colorActivo;
            }
            else
            {
                btn.ForeColor = Color.FromArgb(120, 142, 152);
                btn.BackColor = Color.FromArgb(18, 24, 32);
                btn.FlatAppearance.BorderColor = Color.FromArgb(55, 70, 80);
            }
        }

        private void ActualizarResumenRanura()
        {
            if (lblEstadoRanura == null) return;

            if (dgvPartidas.SelectedRows.Count == 0)
            {
                lblEstadoRanura.Text = "ESTADO: SIN RANURAS GUARDADAS // CARGUE UNA PARTIDA O INICIE UNA NUEVA OPERACIÓN";
                return;
            }

            var fila = dgvPartidas.SelectedRows[0];
            string ranura = fila.Cells["Ranura"]?.Value?.ToString() ?? "-";
            string sector = fila.Cells["Sector"]?.Value?.ToString() ?? "-";
            string nivel = fila.Cells["Nivel"]?.Value?.ToString() ?? "1";
            string vida = fila.Cells["Vida"]?.Value?.ToString() ?? "100";

            lblEstadoRanura.Text = $"RANURA SELECCIONADA: {ranura}  |  SECTOR/REALIDAD: {sector}  |  NVL {nivel}  |  INTEGRIDAD {vida}%";
        }

        private Button CrearBotonHUD(string texto, Point loc, Size size, Color bordeYTexto, Color fondo, Color fondoHover)
        {
            Button btn = new Button
            {
                Text = texto,
                Location = loc,
                Size = size,
                FlatStyle = FlatStyle.Flat,
                ForeColor = bordeYTexto,
                BackColor = fondo,
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = bordeYTexto;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = fondoHover;
            return btn;
        }

        private void DibujarMarcoTactico(Graphics g, int w, int h)
        {
            Color cian = Color.FromArgb(0, 230, 210);
            using (Pen penFino = new Pen(Color.FromArgb(110, 0, 230, 210), 1))
            using (Pen penEsquina = new Pen(cian, 3))
            {
                g.DrawRectangle(penFino, 1, 1, w - 3, h - 3);
                int len = 18;
                g.DrawLine(penEsquina, 8, 8, 8 + len, 8);
                g.DrawLine(penEsquina, 8, 8, 8, 8 + len);

                g.DrawLine(penEsquina, w - 9, 8, w - 9 - len, 8);
                g.DrawLine(penEsquina, w - 9, 8, w - 9, 8 + len);

                g.DrawLine(penEsquina, 8, h - 9, 8 + len, h - 9);
                g.DrawLine(penEsquina, 8, h - 9, 8, h - 9 - len);

                g.DrawLine(penEsquina, w - 9, h - 9, w - 9 - len, h - 9);
                g.DrawLine(penEsquina, w - 9, h - 9, w - 9, h - 9 - len);
            }
        }

        private void FormMenu_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color cian = Color.FromArgb(0, 230, 210);

            using (SolidBrush brushBarra = new SolidBrush(Color.FromArgb(235, 10, 16, 24)))
                g.FillRectangle(brushBarra, 0, 0, this.Width, 36);

            using (Pen penBorde = new Pen(cian, 2))
            using (Pen penLinea = new Pen(Color.FromArgb(100, 0, 230, 210), 1))
            using (Font fontTop = new Font("Consolas", 9.5F, FontStyle.Bold))
            using (Brush brushTexto = new SolidBrush(Color.FromArgb(190, 235, 240)))
            {
                g.DrawRectangle(penBorde, 1, 1, this.Width - 3, this.Height - 3);
                g.DrawLine(penLinea, 0, 36, this.Width, 36);
                g.DrawString("AEGIS-7 ORBITAL TERMINAL // PROTOCOLO RIG v1.0.0-rc.1", fontTop, brushTexto, 14, 10);
            }

            if (_alfaFlashEntrada > 0)
            {
                using SolidBrush flashBrush = new SolidBrush(Color.FromArgb(_alfaFlashEntrada, 240, 246, 255));
                g.FillRectangle(flashBrush, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            }
        }

        private void BtnSincronizar_Click(object? sender, EventArgs e)
        {
            string operador = txtOperador.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(operador))
            {
                MessageBox.Show("INGRESE UN ID DE OPERADOR VÁLIDO.", "ALERTA RIG", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                lblEstadoConexion.Text = $"INICIALIZANDO PERFIL '{operador}'...";
                DatosGuardadoLocal datos = CargarDatosLocales();
                if (!datos.Perfiles.TryGetValue(operador, out var perfil))
                {
                    perfil = new PerfilOperadorLocal { Operador = operador };
                    datos.Perfiles[operador] = perfil;
                    GuardarDatosLocales(datos);
                }

                _idJugadorActual = Math.Abs(operador.GetHashCode()) % 9000 + 1000;
                _nombreOperadorActual = operador;

                lblHeaderOperador.Text = $"OPERADOR: {_nombreOperadorActual} [RIG-{_idJugadorActual}] // REGISTRO DE DESPLIEGUES";

                pnlHudLogin.Visible = false;
                pnlSubMenuPartidas.Visible = true;
                CentrarPaneles();
                RefrescarTablaPartidas();
                AsegurarAudioMenuActivo();
            }
            catch (Exception ex)
            {
                lblEstadoConexion.Text = "FALLO AL CARGAR PERFIL DE OPERADOR";
                MessageBox.Show($"NO SE PUDO INICIALIZAR EL PERFIL:\n{ex.Message}", "ERROR DE SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarTablaPartidas()
        {
            DatosGuardadoLocal datos = CargarDatosLocales();
            datos.Perfiles.TryGetValue(_nombreOperadorActual, out var perfil);

            DataTable tabla = new DataTable("PartidasGuardadas");
            tabla.Columns.Add("IdPartida", typeof(int));
            tabla.Columns.Add("Ranura", typeof(string));
            tabla.Columns.Add("Sector", typeof(string));
            tabla.Columns.Add("Nivel", typeof(int));
            tabla.Columns.Add("Vida", typeof(int));

            if (perfil != null)
            {
                foreach (var p in perfil.Partidas)
                {
                    tabla.Rows.Add(
                        p.IdPartida,
                        p.NombreRanura,
                        p.SectorActual,
                        p.Cadete?.Nivel ?? 1,
                        p.Cadete?.VidaActual ?? 100);
                }
            }

            dgvPartidas.DataSource = tabla;
            if (dgvPartidas.Columns["IdPartida"] != null)
            {
                dgvPartidas.Columns["IdPartida"]!.HeaderText = "ID";
                dgvPartidas.Columns["IdPartida"]!.MinimumWidth = 70;
                dgvPartidas.Columns["IdPartida"]!.FillWeight = 45;
            }
            if (dgvPartidas.Columns["Ranura"] != null)
            {
                dgvPartidas.Columns["Ranura"]!.HeaderText = "RANURA";
                dgvPartidas.Columns["Ranura"]!.FillWeight = 175;
            }
            if (dgvPartidas.Columns["Sector"] != null)
            {
                dgvPartidas.Columns["Sector"]!.HeaderText = "SECTOR / REALIDAD";
                dgvPartidas.Columns["Sector"]!.FillWeight = 135;
            }
            if (dgvPartidas.Columns["Nivel"] != null)
            {
                dgvPartidas.Columns["Nivel"]!.HeaderText = "NVL";
                dgvPartidas.Columns["Nivel"]!.FillWeight = 55;
            }
            if (dgvPartidas.Columns["Vida"] != null)
            {
                dgvPartidas.Columns["Vida"]!.HeaderText = "VIDA";
                dgvPartidas.Columns["Vida"]!.FillWeight = 60;
            }

            bool hayPartidas = dgvPartidas.Rows.Count > 0;
            ConfigurarEstadoBotonAccion(btnContinuarPartida, hayPartidas, Color.FromArgb(0, 255, 175), Color.FromArgb(14, 48, 38));
            ConfigurarEstadoBotonAccion(btnGuardarPartida, hayPartidas, Color.FromArgb(90, 215, 255), Color.FromArgb(14, 36, 52));
            ConfigurarEstadoBotonAccion(btnEliminarRanura, hayPartidas, Color.FromArgb(255, 95, 105), Color.FromArgb(44, 17, 22));
            ActualizarResumenRanura();
        }

        private PartidaCompletaDTO CrearYGuardarPartidaLocal(string prefijoRanura, string sectorInicial, bool conNarrativa)
        {
            DatosGuardadoLocal datos = CargarDatosLocales();
            if (!datos.Perfiles.TryGetValue(_nombreOperadorActual, out var perfil))
            {
                perfil = new PerfilOperadorLocal { Operador = _nombreOperadorActual };
                datos.Perfiles[_nombreOperadorActual] = perfil;
            }

            int idNuevaPartida = datos.SiguienteIdPartida++;
            string nombreRanura = $"{prefijoRanura}-{_nombreOperadorActual}-{DateTime.Now:HHmmss}";

            PartidaCompletaDTO partidaNueva = new PartidaCompletaDTO
            {
                IdPartida = idNuevaPartida,
                NombreRanura = nombreRanura,
                SectorActual = sectorInicial,
                TurnosJugados = 0,
                Cadete = new EstadoCadeteDTO
                {
                    VidaActual = 100,
                    VidaMax = 100,
                    ExperienciaXP = 0,
                    Nivel = 1,
                    PosicionX = 0,
                    PosicionY = 0,
                    CargasEMP = 2
                },
                Entidades = new List<EntidadMapaDTO>()
            };

            perfil.Partidas.Add(partidaNueva);
            GuardarDatosLocales(datos);
            return partidaNueva;
        }

        private void LanzarMapaConPartida(PartidaCompletaDTO partida, bool mostrarNarrativa)
        {
            DetenerAudioMenu();
            this.Hide();

            if (mostrarNarrativa)
            {
                using FormNarrativa narrativa = new FormNarrativa();
                narrativa.ShowDialog();
            }

            FormMapa2D mapa = new FormMapa2D
            {
                PartidaActivaSQL = partida
            };
            mapa.FormClosed += (s, args) =>
            {
                if (mapa.PartidaActivaSQL != null)
                {
                    GuardarPartidaEnArchivo(mapa.PartidaActivaSQL);
                }

                RefrescarTablaPartidas();
                this.Show();
                CentrarPaneles();
                DispararFlashCamara(_opciones.IntensidadFlash);
                AsegurarAudioMenuActivo();
            };
            mapa.Show();
        }

        private void GuardarPartidaEnArchivo(PartidaCompletaDTO partidaActualizada)
        {
            DatosGuardadoLocal datos = CargarDatosLocales();
            if (!datos.Perfiles.TryGetValue(_nombreOperadorActual, out var perfil))
            {
                perfil = new PerfilOperadorLocal { Operador = _nombreOperadorActual };
                datos.Perfiles[_nombreOperadorActual] = perfil;
            }

            int idx = perfil.Partidas.FindIndex(p => p.IdPartida == partidaActualizada.IdPartida);
            if (idx >= 0)
            {
                perfil.Partidas[idx] = partidaActualizada;
            }
            else
            {
                if (partidaActualizada.IdPartida <= 0)
                    partidaActualizada.IdPartida = datos.SiguienteIdPartida++;
                perfil.Partidas.Add(partidaActualizada);
            }

            GuardarDatosLocales(datos);
        }

        private void BtnNuevaPartida_Click(object? sender, EventArgs e)
        {
            try
            {
                PartidaCompletaDTO partidaNueva = CrearYGuardarPartidaLocal("OP", "Cubierta 15x12", true);
                LanzarMapaConPartida(partidaNueva, true);
            }
            catch (Exception ex)
            {
                AsegurarAudioMenuActivo();
                MessageBox.Show($"ERROR AL CREAR NUEVA OPERACIÓN:\n{ex.Message}", "ERROR DE SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardarPartida_Click(object? sender, EventArgs e)
        {
            if (dgvPartidas.SelectedRows.Count == 0)
            {
                MessageBox.Show("SELECCIONE UNA RANURA PARA GUARDAR SU ESTADO.", "GUARDAR PARTIDA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idPartida = Convert.ToInt32(dgvPartidas.SelectedRows[0].Cells["IdPartida"].Value);
                DatosGuardadoLocal datos = CargarDatosLocales();
                if (!datos.Perfiles.TryGetValue(_nombreOperadorActual, out var perfil))
                    return;

                PartidaCompletaDTO? partida = perfil.Partidas.FirstOrDefault(p => p.IdPartida == idPartida);
                if (partida == null) return;

                partida.Cadete ??= new EstadoCadeteDTO
                {
                    VidaActual = 100,
                    VidaMax = 100,
                    Nivel = 1,
                    CargasEMP = 2
                };

                GuardarDatosLocales(datos);
                RefrescarTablaPartidas();
                lblEstadoRanura.Text = $"PARTIDA GUARDADA EN ARCHIVO LOCAL: {partida.NombreRanura} [{partida.SectorActual}]";
                MessageBox.Show($"RANURA '{partida.NombreRanura}' GUARDADA CORRECTAMENTE.", "PARTIDA GUARDADA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR AL GUARDAR PARTIDA:\n{ex.Message}", "ERROR DE SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnContinuarPartida_Click(object? sender, EventArgs e)
        {
            if (dgvPartidas.SelectedRows.Count == 0)
            {
                MessageBox.Show("SELECCIONE UNA RANURA GUARDADA PARA CARGAR.", "CARGAR PARTIDA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idPartida = Convert.ToInt32(dgvPartidas.SelectedRows[0].Cells["IdPartida"].Value);
                DatosGuardadoLocal datos = CargarDatosLocales();
                PartidaCompletaDTO? partida = null;

                if (datos.Perfiles.TryGetValue(_nombreOperadorActual, out var perfil))
                {
                    partida = perfil.Partidas.FirstOrDefault(p => p.IdPartida == idPartida);
                }

                if (partida == null)
                {
                    MessageBox.Show("NO SE PUDO RECUPERAR EL REGISTRO DE LA RANURA.", "ERROR DE LECTURA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LanzarMapaConPartida(partida, false);
            }
            catch (Exception ex)
            {
                AsegurarAudioMenuActivo();
                MessageBox.Show($"ERROR AL CARGAR PARTIDA:\n{ex.Message}", "ERROR DE SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCooperativo_Click(object? sender, EventArgs e)
        {
            try
            {
                PartidaCompletaDTO partidaCoop = CrearYGuardarPartidaLocal("COOP", "CO-OP // Cubierta 15x12", false);
                LanzarMapaConPartida(partidaCoop, false);
            }
            catch (Exception ex)
            {
                AsegurarAudioMenuActivo();
                MessageBox.Show($"ERROR AL INICIAR MODO COOPERATIVO:\n{ex.Message}", "ERROR DE SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExplorarRealidades_Click(object? sender, EventArgs e)
        {
            using Form selector = new Form
            {
                Text = "EXPLORAR REALIDADES // AEGIS-7",
                Size = new Size(540, 320),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(11, 18, 28),
                ForeColor = Color.FromArgb(220, 240, 245),
                Font = new Font("Consolas", 10F, FontStyle.Bold)
            };

            Label lblTitulo = new Label
            {
                Text = "SELECCIONE UNA REALIDAD PARA DESPLEGAR:",
                Location = new Point(24, 20),
                Size = new Size(480, 24),
                ForeColor = Color.FromArgb(215, 130, 255)
            };
            selector.Controls.Add(lblTitulo);

            ListBox lstRealidades = new ListBox
            {
                Location = new Point(24, 54),
                Size = new Size(476, 135),
                BackColor = Color.FromArgb(16, 26, 40),
                ForeColor = Color.FromArgb(0, 240, 220),
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };
            lstRealidades.Items.AddRange(new object[]
            {
                "REALIDAD ALPHA // CUBIERTA ESTÁNDAR",
                "REALIDAD BETA // ECO DE SEÑAL INTERFERIDA",
                "REALIDAD GAMMA // NÚCLEO DE CONTENCIÓN"
            });
            lstRealidades.SelectedIndex = 0;
            selector.Controls.Add(lstRealidades);

            Button btnDesplegar = CrearBotonHUD(
                "DESPLEGAR EN REALIDAD",
                new Point(24, 208),
                new Size(228, 44),
                Color.FromArgb(215, 130, 255),
                Color.FromArgb(36, 18, 52),
                Color.FromArgb(62, 30, 86));
            btnDesplegar.Click += (s, args) =>
            {
                selector.DialogResult = DialogResult.OK;
                selector.Close();
            };
            selector.Controls.Add(btnDesplegar);

            Button btnCancelar = CrearBotonHUD(
                "CANCELAR",
                new Point(272, 208),
                new Size(228, 44),
                Color.FromArgb(175, 205, 215),
                Color.FromArgb(22, 30, 40),
                Color.FromArgb(38, 52, 68));
            btnCancelar.Click += (s, args) =>
            {
                selector.DialogResult = DialogResult.Cancel;
                selector.Close();
            };
            selector.Controls.Add(btnCancelar);

            if (selector.ShowDialog(this) == DialogResult.OK)
            {
                string realidadElegida = lstRealidades.SelectedItem?.ToString() ?? "REALIDAD ALPHA // CUBIERTA ESTÁNDAR";
                PartidaCompletaDTO partidaRealidad = CrearYGuardarPartidaLocal("REAL", realidadElegida, false);
                LanzarMapaConPartida(partidaRealidad, false);
            }
        }

        private void BtnOpciones_Click(object? sender, EventArgs e)
        {
            using Form dlg = new Form
            {
                Text = "OPCIONES DEL SISTEMA // RIG",
                Size = new Size(480, 270),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(11, 18, 28),
                ForeColor = Color.FromArgb(220, 240, 245),
                Font = new Font("Consolas", 10F, FontStyle.Bold)
            };

            CheckBox chkAudio = new CheckBox
            {
                Text = "AUDIO ORBITAL DEL MENÚ ACTIVADO",
                Checked = _opciones.AudioMenuActivo,
                Location = new Point(28, 28),
                Size = new Size(410, 32),
                ForeColor = Color.FromArgb(0, 240, 220)
            };
            dlg.Controls.Add(chkAudio);

            CheckBox chkFlash = new CheckBox
            {
                Text = "DESTELLO DE CÁMARA AL VOLVER DEL MAPA",
                Checked = _opciones.IntensidadFlash > 0,
                Location = new Point(28, 70),
                Size = new Size(410, 32),
                ForeColor = Color.FromArgb(255, 190, 55)
            };
            dlg.Controls.Add(chkFlash);

            Button btnGuardarCfg = CrearBotonHUD(
                "GUARDAR OPCIONES",
                new Point(28, 155),
                new Size(200, 44),
                Color.FromArgb(0, 255, 175),
                Color.FromArgb(14, 48, 38),
                Color.FromArgb(22, 76, 60));
            btnGuardarCfg.Click += (s, args) =>
            {
                _opciones.AudioMenuActivo = chkAudio.Checked;
                _opciones.IntensidadFlash = chkFlash.Checked ? 190 : 0;
                GuardarOpcionesLocales();

                if (_opciones.AudioMenuActivo)
                    AsegurarAudioMenuActivo();
                else
                    DetenerAudioMenu();

                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            };
            dlg.Controls.Add(btnGuardarCfg);

            Button btnCerrarCfg = CrearBotonHUD(
                "CERRAR",
                new Point(244, 155),
                new Size(194, 44),
                Color.FromArgb(175, 205, 215),
                Color.FromArgb(22, 30, 40),
                Color.FromArgb(38, 52, 68));
            btnCerrarCfg.Click += (s, args) => dlg.Close();
            dlg.Controls.Add(btnCerrarCfg);

            dlg.ShowDialog(this);
        }

        private void BtnEliminarRanura_Click(object? sender, EventArgs e)
        {
            if (dgvPartidas.SelectedRows.Count == 0) return;

            int idPartida = Convert.ToInt32(dgvPartidas.SelectedRows[0].Cells["IdPartida"].Value);
            string ranura = dgvPartidas.SelectedRows[0].Cells["Ranura"].Value?.ToString() ?? idPartida.ToString();

            DialogResult confirm = MessageBox.Show(
                $"¿ELIMINAR PERMANENTEMENTE LA RANURA '{ranura}'?",
                "CONFIRMAR BORRADO",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                DatosGuardadoLocal datos = CargarDatosLocales();
                if (datos.Perfiles.TryGetValue(_nombreOperadorActual, out var perfil))
                {
                    perfil.Partidas.RemoveAll(p => p.IdPartida == idPartida);
                    GuardarDatosLocales(datos);
                    RefrescarTablaPartidas();
                }
            }
        }

        private void BtnPurgar_Click(object? sender, EventArgs e)
        {
            string operador = txtOperador.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(operador))
            {
                MessageBox.Show("INGRESE EL ID DE OPERADOR QUE DESEA BORRAR.", "ALERTA RIG", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"¿CONFIRMA ELIMINAR PERMANENTEMENTE EL PERFIL '{operador}' Y TODAS SUS PARTIDAS GUARDADAS?",
                "BORRAR PERFIL",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    DatosGuardadoLocal datos = CargarDatosLocales();
                    bool eliminado = datos.Perfiles.Remove(operador);
                    if (eliminado)
                    {
                        GuardarDatosLocales(datos);
                        MessageBox.Show($"PERFIL '{operador}' Y SUS PARTIDAS HAN SIDO ELIMINADOS.", "PERFIL ELIMINADO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtOperador.Clear();
                    }
                    else
                    {
                        MessageBox.Show($"NO SE ENCONTRÓ NINGÚN PERFIL CON EL ID '{operador}'.", "SIN COINCIDENCIAS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"ERROR AL BORRAR PERFIL:\n{ex.Message}", "ERROR DE SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
