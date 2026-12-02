using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using NexusVideojuegoEngine.Data;
using NexusVideojuegoEngine.Models;

namespace NexusVideojuegoEngine
{
    public partial class FormMenu : Form
    {
        // Panel 1: Login de Operador
        private Panel pnlHudLogin = null!;
        private Label lblTituloJuego = null!;
        private Label lblSubtituloOperador = null!;
        private TextBox txtOperador = null!;
        private Button btnSincronizar = null!;
        private Button btnPurgar = null!;

        // Panel 2: Submenú Principal de Partidas (Bóveda del Operador)
        private Panel pnlSubMenuPartidas = null!;
        private Label lblHeaderOperador = null!;
        private DataGridView dgvPartidas = null!;
        private Button btnNuevaPartida = null!;
        private Button btnContinuarPartida = null!;
        private Button btnEliminarRanura = null!;
        private Button btnReportesSQL = null!;
        private Button btnCerrarSesion = null!;

        private Button btnCerrar = null!;

        // Estado del operador autenticado
        private int _idJugadorActual = 0;
        private string _nombreOperadorActual = string.Empty;

        // Arrastre de ventana sin bordes
        private bool arrastrando = false;
        private Point puntoInicioArrastre = Point.Empty;

        public FormMenu()
        {
            InitializeComponent();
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

                    // Busca el botón principal aunque esté dentro de un Panel
                    void PulsarBotonPrincipal(Control.ControlCollection controles)
                    {
                        foreach (Control c in controles)
                        {
                            if (c is Button btn && btn.Enabled && btn.Visible &&
                               (btn.Text.Contains("INICIAR", StringComparison.OrdinalIgnoreCase) ||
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

        private void ConstruirInterfazSciFi()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(960, 540);
            this.BackColor = Color.FromArgb(10, 14, 20);
            this.DoubleBuffered = true;

            foreach (Control c in this.Controls)
                c.Visible = false;

            Image? fondo = GestorRecursos.CargarImagen("bg_menu_aegis.jpg")
                           ?? GestorRecursos.CargarImagen("bg_menu_aegis.png");
            if (fondo != null)
            {
                this.BackgroundImage = fondo;
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            // Botón [X]
            btnCerrar = new Button
            {
                Text = "[X]",
                Size = new Size(46, 28),
                Location = new Point(this.Width - 54, 4),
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

            this.Paint += FormMenu_Paint;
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
        }

        private void ConstruirPanelLogin()
        {
            pnlHudLogin = new Panel
            {
                Size = new Size(560, 270),
                Location = new Point((this.Width - 560) / 2, (this.Height - 270) / 2 + 10),
                BackColor = Color.FromArgb(210, 10, 18, 28)
            };
            pnlHudLogin.Paint += (s, e) => DibujarMarcoTactico(e.Graphics, pnlHudLogin.Width, pnlHudLogin.Height);
            this.Controls.Add(pnlHudLogin);

            lblTituloJuego = new Label
            {
                Text = "DEAD SIGNAL: PROTOCOLO RIG",
                Font = new Font("Consolas", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 220),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(520, 42),
                Location = new Point(20, 26),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHudLogin.Controls.Add(lblTituloJuego);

            lblSubtituloOperador = new Label
            {
                Text = "ID DE OPERADOR:",
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(160, 210, 215),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(55, 86)
            };
            pnlHudLogin.Controls.Add(lblSubtituloOperador);

            txtOperador = new TextBox
            {
                Text = "QA_VANCE",
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 210),
                BackColor = Color.FromArgb(12, 20, 30),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(450, 34),
                Location = new Point(55, 110),
                CharacterCasing = CharacterCasing.Upper
            };
            pnlHudLogin.Controls.Add(txtOperador);

            btnSincronizar = CrearBotonHUD("SINCRONIZAR RIG (SQL)", new Point(55, 175), new Size(220, 42), Color.FromArgb(0, 240, 210), Color.FromArgb(14, 42, 46));
            btnSincronizar.Click += BtnSincronizar_Click;
            pnlHudLogin.Controls.Add(btnSincronizar);

            btnPurgar = CrearBotonHUD("PURGAR TARJETA RIG", new Point(285, 175), new Size(220, 42), Color.FromArgb(255, 85, 90), Color.FromArgb(46, 16, 20));
            btnPurgar.Click += BtnPurgar_Click;
            pnlHudLogin.Controls.Add(btnPurgar);
        }

        private void ConstruirPanelSubMenuPartidas()
        {
            pnlSubMenuPartidas = new Panel
            {
                Size = new Size(760, 410),
                Location = new Point((this.Width - 760) / 2, 68),
                BackColor = Color.FromArgb(225, 10, 16, 26),
                Visible = false
            };
            pnlSubMenuPartidas.Paint += (s, e) => DibujarMarcoTactico(e.Graphics, pnlSubMenuPartidas.Width, pnlSubMenuPartidas.Height);
            this.Controls.Add(pnlSubMenuPartidas);

            lblHeaderOperador = new Label
            {
                Text = "OPERADOR ACTIVO // BÓVEDA DE MEMORIA SQL",
                Font = new Font("Consolas", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 220),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(25, 20)
            };
            pnlSubMenuPartidas.Controls.Add(lblHeaderOperador);

            Label lblSub = new Label
            {
                Text = "SELECCIONE UNA RANURA GUARDADA PARA CONTINUAR O INICIE UN NUEVO DESPLIEGUE:",
                Font = new Font("Consolas", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(170, 210, 220),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(25, 48)
            };
            pnlSubMenuPartidas.Controls.Add(lblSub);

            // Tabla estilo Dark Sci-Fi para las partidas guardadas
            dgvPartidas = new DataGridView
            {
                Location = new Point(25, 76),
                Size = new Size(710, 210),
                BackgroundColor = Color.FromArgb(12, 18, 28),
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(30, 65, 75)
            };
            dgvPartidas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(16, 36, 46);
            dgvPartidas.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 240, 220);
            dgvPartidas.ColumnHeadersDefaultCellStyle.Font = new Font("Consolas", 9F, FontStyle.Bold);
            dgvPartidas.DefaultCellStyle.BackColor = Color.FromArgb(14, 22, 32);
            dgvPartidas.DefaultCellStyle.ForeColor = Color.FromArgb(215, 235, 240);
            dgvPartidas.DefaultCellStyle.Font = new Font("Consolas", 9F, FontStyle.Regular);
            dgvPartidas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 95, 105);
            dgvPartidas.DefaultCellStyle.SelectionForeColor = Color.White;
            pnlSubMenuPartidas.Controls.Add(dgvPartidas);

            // Fila 1 de botones: Continuar y Nueva Partida
            btnContinuarPartida = CrearBotonHUD("CONTINUAR PARTIDA [LOAD]", new Point(25, 302), new Size(345, 42), Color.FromArgb(0, 255, 170), Color.FromArgb(14, 48, 36));
            btnContinuarPartida.Click += BtnContinuarPartida_Click;
            pnlSubMenuPartidas.Controls.Add(btnContinuarPartida);

            btnNuevaPartida = CrearBotonHUD("NUEVA OPERACIÓN [NEW]", new Point(390, 302), new Size(345, 42), Color.FromArgb(0, 240, 220), Color.FromArgb(14, 42, 52));
            btnNuevaPartida.Click += BtnNuevaPartida_Click;
            pnlSubMenuPartidas.Controls.Add(btnNuevaPartida);

            // Fila 2 de botones: Eliminar Ranura, Reportes SQL y Cerrar Sesión
            btnEliminarRanura = CrearBotonHUD("ELIMINAR RANURA [DEL]", new Point(25, 354), new Size(225, 36), Color.FromArgb(255, 85, 95), Color.FromArgb(46, 16, 20));
            btnEliminarRanura.Click += BtnEliminarRanura_Click;
            pnlSubMenuPartidas.Controls.Add(btnEliminarRanura);

            btnReportesSQL = CrearBotonHUD("AUDITORÍA SQL [REPORTS]", new Point(268, 354), new Size(225, 36), Color.FromArgb(255, 185, 50), Color.FromArgb(45, 34, 14));
            btnReportesSQL.Click += (s, e) =>
            {
                using FormReportesYDataSets rep = new FormReportesYDataSets();
                rep.ShowDialog();
            };
            pnlSubMenuPartidas.Controls.Add(btnReportesSQL);

            btnCerrarSesion = CrearBotonHUD("CAMBIAR OPERADOR", new Point(510, 354), new Size(225, 36), Color.FromArgb(170, 200, 210), Color.FromArgb(22, 30, 40));
            btnCerrarSesion.Click += (s, e) =>
            {
                pnlSubMenuPartidas.Visible = false;
                pnlHudLogin.Visible = true;
            };
            pnlSubMenuPartidas.Controls.Add(btnCerrarSesion);
        }

        private Button CrearBotonHUD(string texto, Point loc, Size size, Color bordeYTexto, Color fondo)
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

            using (SolidBrush brushBarra = new SolidBrush(Color.FromArgb(230, 10, 16, 24)))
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
        }

        private void BtnSincronizar_Click(object? sender, EventArgs e)
        {
            string operador = txtOperador.Text.Trim();
            if (string.IsNullOrEmpty(operador))
            {
                MessageBox.Show("INGRESE UN ID DE OPERADOR VÁLIDO.", "ALERTA RIG", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                GestorBD db = new GestorBD();
                var (idJugador, esNuevo) = db.ObtenerORegistrarJugador(operador, $"RIG-{operador}");

                _idJugadorActual = idJugador;
                _nombreOperadorActual = operador;

                lblHeaderOperador.Text = $"OPERADOR: {_nombreOperadorActual} [ID #{_idJugadorActual}] // BÓVEDA DE MEMORIA";

                pnlHudLogin.Visible = false;
                pnlSubMenuPartidas.Visible = true;
                RefrescarTablaPartidas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR DE ENLACE CON BÓVEDA SQL:\n{ex.Message}", "FALLO DE TELEMETRÍA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarTablaPartidas()
        {
            GestorBD db = new GestorBD();
            DataSet ds = db.ObtenerPartidasDataSet(_idJugadorActual);
            if (ds.Tables.Contains("PartidasGuardadas"))
            {
                dgvPartidas.DataSource = ds.Tables["PartidasGuardadas"];
                if (dgvPartidas.Columns["IdPartida"] != null)
                {
                    dgvPartidas.Columns["IdPartida"]!.FillWeight = 45;
                }
            }
            btnContinuarPartida.Enabled = dgvPartidas.Rows.Count > 0;
            btnEliminarRanura.Enabled = dgvPartidas.Rows.Count > 0;
        }

        private void BtnNuevaPartida_Click(object? sender, EventArgs e)
        {
            try
            {
                GestorBD db = new GestorBD();
                string nombreRanura = $"OP-{_nombreOperadorActual}-{DateTime.Now:HHmmss}";

                EstadoCadeteDTO estadoInicial = new EstadoCadeteDTO
                {
                    VidaActual = 100,
                    VidaMax = 100,
                    ExperienciaXP = 0,
                    Nivel = 1,
                    PosicionX = 0,
                    PosicionY = 0,
                    CargasEMP = 2
                };

                int idNuevaPartida = db.CrearNuevaPartida(_idJugadorActual, nombreRanura, estadoInicial, new List<EntidadMapaDTO>());
                PartidaCompletaDTO? partidaNueva = db.CargarPartidaCompleta(idNuevaPartida);

                this.Hide();
                using (FormNarrativa narrativa = new FormNarrativa())
                {
                    narrativa.ShowDialog();
                }

                FormMapa2D mapa = new FormMapa2D
                {
                    PartidaActivaSQL = partidaNueva
                };
                mapa.FormClosed += (s, args) =>
                {
                    RefrescarTablaPartidas();
                    this.Show();
                };
                mapa.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR AL CREAR NUEVA OPERACIÓN EN SQL:\n{ex.Message}", "ERROR SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnContinuarPartida_Click(object? sender, EventArgs e)
        {
            if (dgvPartidas.SelectedRows.Count == 0)
            {
                MessageBox.Show("SELECCIONE UNA RANURA GUARDADA EN LA TABLA.", "BÓVEDA SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idPartida = Convert.ToInt32(dgvPartidas.SelectedRows[0].Cells["IdPartida"].Value);
                GestorBD db = new GestorBD();
                PartidaCompletaDTO? partida = db.CargarPartidaCompleta(idPartida);

                if (partida == null)
                {
                    MessageBox.Show("NO SE PUDO RECUPERAR EL REGISTRO DE LA RANURA.", "ERROR DE LECTURA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Hide();
                FormMapa2D mapa = new FormMapa2D
                {
                    PartidaActivaSQL = partida
                };
                mapa.FormClosed += (s, args) =>
                {
                    RefrescarTablaPartidas();
                    this.Show();
                };
                mapa.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR AL CARGAR PARTIDA:\n{ex.Message}", "ERROR SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarRanura_Click(object? sender, EventArgs e)
        {
            if (dgvPartidas.SelectedRows.Count == 0) return;

            int idPartida = Convert.ToInt32(dgvPartidas.SelectedRows[0].Cells["IdPartida"].Value);
            string ranura = dgvPartidas.SelectedRows[0].Cells["Ranura"].Value?.ToString() ?? idPartida.ToString();

            DialogResult confirm = MessageBox.Show(
                $"¿ELIMINAR PERMANENTEMENTE LA RANURA '{ranura}' (ID #{idPartida})?",
                "CONFIRMAR BORRADO SQL",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                GestorBD db = new GestorBD();
                if (db.EliminarPartida(idPartida))
                {
                    RefrescarTablaPartidas();
                }
            }
        }

        private void BtnPurgar_Click(object? sender, EventArgs e)
        {
            string operador = txtOperador.Text.Trim();
            if (string.IsNullOrEmpty(operador))
            {
                MessageBox.Show("INGRESE EL ID DE OPERADOR QUE DESEA ELIMINAR.", "ALERTA RIG", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"¿CONFIRMA ELIMINAR PERMANENTEMENTE AL OPERADOR '{operador}' Y TODAS SUS PARTIDAS EN SQL SERVER?",
                "PURGA DE DATOS // CRUD DELETE",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    GestorBD db = new GestorBD();
                    bool eliminado = db.PurgarJugadorCompleto(operador);

                    if (eliminado)
                    {
                        MessageBox.Show($"OPERADOR '{operador}' Y SU HISTORIAL HAN SIDO PURGADOS DE LA BASE DE DATOS.", "PURGA COMPLETADA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtOperador.Clear();
                    }
                    else
                    {
                        MessageBox.Show($"NO SE ENCONTRÓ NINGÚN REGISTRO CON EL ID '{operador}'.", "SIN COINCIDENCIAS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"ERROR AL PURGAR REGISTRO:\n{ex.Message}", "ERROR SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}