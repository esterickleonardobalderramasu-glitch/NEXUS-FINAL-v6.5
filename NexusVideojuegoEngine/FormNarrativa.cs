using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace NexusVideojuegoEngine
{
    public partial class FormNarrativa : Form
    {
        private RichTextBox rtbBitacora = null!;
        private Button btnOmitir = null!;
        private Button btnContinuar = null!;
        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Panel pnlVisorSeñal = null!;
        private System.Windows.Forms.Timer tmrEscritura = null!;
        private System.Windows.Forms.Timer tmrRadar = null!;
        private System.Windows.Forms.Timer? _tmrFlashSalida;
        private AudioTerrorAmbiental? _audioAmbiental;

        private bool arrastrando = false;
        private Point puntoInicioArrastre = Point.Empty;
        private double anguloRadar = 0;
        private int _alfaFlashSalida = 0;
        private bool _cerrandoConFlash = false;

        private readonly string textoNarrativa =
            "[SEÑAL DE SOCORRO INTERCEPTADA // FRECUENCIA 404.9 MHz]\n" +
            "[ORIGEN: ESTACIÓN DE INGENIERÍA ORBITAL AEGIS-7 // SECTOR NEXUS-09]\n" +
            "---------------------------------------------------------------------\n\n" +
            "BITÁCORA DE EMERGENCIA — DÍA 14 TRAS EL COLAPSO DEL NÚCLEO:\n" +
            "La estación permanece a la deriva en órbita baja. La IA de contención,\n" +
            "corrompida tras la sobrecarga del reactor, ha sellado los mamparos\n" +
            "internos y liberado unidades autónomas de purga en todas las cubiertas.\n\n" +
            "OPERADOR ACTIVO: CADETE EXO (BRIGADA DE MANTENIMIENTO TÁCTICO).\n" +
            "Tu traje RIG registra fluctuaciones críticas en el casco. Equipado con\n" +
            "un emisor de Pulso EMP de corto alcance, deberás usar los mamparos\n" +
            "blindados como cobertura para romper la línea de visión de las miras\n" +
            "láser enemigas, recuperar los Núcleos de Energía antes de que las\n" +
            "unidades hostiles los absorban y resistir junto al último Rover Torreta\n" +
            "operativo en el perímetro sur.\n\n" +
            ">>> ADVERTENCIA DE VOLTAJE: PÉRDIDA DE MEMORIA VOLÁTIL <<<\n" +
            "Las caídas de tensión en la red eléctrica borran la caché local del RIG:\n" +
            "si desconectas sin respaldo, tus coordenadas y registros vitales se\n" +
            "perderán en el vacío.\n\n" +
            ">>> PROTOCOLO DE SUPERVIVENCIA: BÓVEDA DE MEMORIA <<<\n" +
            "Enlaza tu tarjeta RIG en las Terminales Blindadas de cada cubierta para\n" +
            "consolidar tu estado vital, experiencia y posición en la matriz central.\n" +
            "Sobrevive. Consolida tu avance. No dejes que la estación te olvide.";

        private int indiceCaracter = 0;

        public FormNarrativa()
        {
            InitializeComponent();
            ConstruirInterfazNarrativa();
        }

        private static void HabilitarDoubleBuffer(Control ctrl)
        {
            typeof(Control).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                ctrl,
                new object[] { true });
        }

        private void ConstruirInterfazNarrativa()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(9, 3, 5);
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            foreach (Control c in this.Controls)
                c.Visible = false;

            lblTitulo = new Label
            {
                Text = "TERMINAL DE MANDO // TRANSMISIÓN INTERCEPTADA",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(235, 55, 65),
                BackColor = Color.FromArgb(12, 4, 6),
                AutoSize = true
            };
            this.Controls.Add(lblTitulo);

            lblSubtitulo = new Label
            {
                Text = "ENLACE ENCRIPTADO — ESTACIÓN ORBITAL AEGIS-7 // CUBIERTA DE CONTENCIÓN",
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(210, 120, 125),
                BackColor = Color.FromArgb(12, 4, 6),
                AutoSize = true
            };
            this.Controls.Add(lblSubtitulo);

            pnlVisorSeñal = new Panel
            {
                Size = new Size(240, 420),
                BackColor = Color.FromArgb(18, 7, 10)
            };
            HabilitarDoubleBuffer(pnlVisorSeñal);
            pnlVisorSeñal.Paint += PnlVisorSeñal_Paint;
            this.Controls.Add(pnlVisorSeñal);

            rtbBitacora = new RichTextBox
            {
                Size = new Size(760, 420),
                BackColor = Color.FromArgb(14, 5, 8),
                ForeColor = Color.FromArgb(235, 195, 195),
                Font = new Font("Consolas", 10.5F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            this.Controls.Add(rtbBitacora);

            btnOmitir = new Button
            {
                Text = "DECODIFICAR TODO [>>]",
                Size = new Size(230, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(28, 10, 14),
                ForeColor = Color.FromArgb(215, 165, 170),
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOmitir.FlatAppearance.BorderColor = Color.FromArgb(135, 30, 38);
            btnOmitir.FlatAppearance.BorderSize = 1;
            btnOmitir.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 14, 20);
            btnOmitir.Click += (s, e) => CompletarTextoInmediato();
            this.Controls.Add(btnOmitir);

            btnContinuar = new Button
            {
                Text = "INICIAR DESPLIEGUE TÁCTICO",
                Size = new Size(280, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(58, 12, 18),
                ForeColor = Color.FromArgb(255, 80, 90),
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnContinuar.FlatAppearance.BorderColor = Color.FromArgb(215, 40, 52);
            btnContinuar.FlatAppearance.BorderSize = 1;
            btnContinuar.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 18, 26);
            btnContinuar.Click += (s, e) => CerrarNarrativa();
            this.Controls.Add(btnContinuar);

            PosicionarControles();

            tmrEscritura = new System.Windows.Forms.Timer { Interval = 26 };
            tmrEscritura.Tick += TmrEscritura_Tick;
            tmrEscritura.Start();

            tmrRadar = new System.Windows.Forms.Timer { Interval = 90 };
            tmrRadar.Tick += (s, e) =>
            {
                anguloRadar = (anguloRadar + 0.16) % (Math.PI * 2);
                pnlVisorSeñal.Invalidate();
            };
            tmrRadar.Start();

            _audioAmbiental = new AudioTerrorAmbiental();
            _audioAmbiental.IniciarEnSegundoPlano(segundosDuracion: 24);

            this.Resize += (s, e) => PosicionarControles();
            this.Paint += FormNarrativa_Paint;
            this.KeyDown += FormNarrativa_KeyDown;
            this.FormClosing += FormNarrativa_FormClosing;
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

        private void PosicionarControles()
        {
            int anchoBloque = rtbBitacora.Width + 20 + pnlVisorSeñal.Width;
            int altoBloque = 42 + 24 + rtbBitacora.Height + 18 + btnContinuar.Height;

            int left = Math.Max(32, (this.ClientSize.Width - anchoBloque) / 2);
            int top = Math.Max(56, (this.ClientSize.Height - altoBloque) / 2);

            lblTitulo.Location = new Point(left, top);
            lblSubtitulo.Location = new Point(left + 2, top + 32);

            int topCuerpo = top + 62;
            rtbBitacora.Location = new Point(left, topCuerpo);
            pnlVisorSeñal.Location = new Point(left + rtbBitacora.Width + 20, topCuerpo);

            int topBotones = topCuerpo + rtbBitacora.Height + 18;
            btnOmitir.Location = new Point(left, topBotones);
            btnContinuar.Location = new Point(left + anchoBloque - btnContinuar.Width, topBotones);
        }

        private void FormNarrativa_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (indiceCaracter < textoNarrativa.Length)
                    CompletarTextoInmediato();
                else
                    CerrarNarrativa();
            }
        }

        private void CerrarNarrativa()
        {
            if (_cerrandoConFlash) return;
            _cerrandoConFlash = true;

            tmrEscritura?.Stop();
            tmrRadar?.Stop();
            _audioAmbiental?.DetenerConDesvanecimiento(200);
            _audioAmbiental = null;

            _alfaFlashSalida = 220;
            this.Invalidate();

            _tmrFlashSalida = new System.Windows.Forms.Timer { Interval = 25 };
            _tmrFlashSalida.Tick += (s, e) =>
            {
                _alfaFlashSalida -= 95;
                if (_alfaFlashSalida <= 0)
                {
                    _alfaFlashSalida = 0;
                    _tmrFlashSalida?.Stop();
                    _tmrFlashSalida?.Dispose();
                    _tmrFlashSalida = null;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    this.Invalidate();
                }
            };
            _tmrFlashSalida.Start();
        }

        private void TmrEscritura_Tick(object? sender, EventArgs e)
        {
            if (indiceCaracter < textoNarrativa.Length)
            {
                int paso = Math.Min(5, textoNarrativa.Length - indiceCaracter);
                rtbBitacora.AppendText(textoNarrativa.Substring(indiceCaracter, paso));
                indiceCaracter += paso;

                if (indiceCaracter % 15 == 0 || indiceCaracter >= textoNarrativa.Length)
                {
                    rtbBitacora.SelectionStart = rtbBitacora.Text.Length;
                    rtbBitacora.ScrollToCaret();
                }
            }
            else
            {
                tmrEscritura.Stop();
                btnOmitir.Enabled = false;
            }
        }

        private void CompletarTextoInmediato()
        {
            tmrEscritura.Stop();
            rtbBitacora.Text = textoNarrativa;
            indiceCaracter = textoNarrativa.Length;
            btnOmitir.Enabled = false;
            rtbBitacora.SelectionStart = 0;
            rtbBitacora.ScrollToCaret();
        }

        private void FormNarrativa_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color sangreOscura = Color.FromArgb(180, 25, 32);
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            int franjaInferior = Math.Max(36, h / 16);

            using (SolidBrush manchaProfunda = new SolidBrush(Color.FromArgb(28, 75, 10, 16)))
            using (SolidBrush manchaSangre = new SolidBrush(Color.FromArgb(20, 125, 14, 22)))
            using (Pen vetaSangre = new Pen(Color.FromArgb(24, 110, 12, 20), 2))
            {
                g.FillEllipse(manchaProfunda, -60, 45, 360, 240);
                g.FillEllipse(manchaSangre, 90, 145, 95, 55);
                g.FillEllipse(manchaSangre, 175, 95, 42, 28);

                g.FillEllipse(manchaProfunda, w - 310, h - 270, 380, 250);
                g.FillEllipse(manchaSangre, w - 240, h - 190, 110, 65);
                g.FillEllipse(manchaSangre, w - 340, h - 130, 48, 30);

                g.DrawLine(vetaSangre, 130, 185, 126, 265);
                g.DrawLine(vetaSangre, 152, 192, 155, 245);
                g.DrawLine(vetaSangre, w - 180, h - 140, w - 183, h - 75);
            }

            using (SolidBrush brushCine = new SolidBrush(Color.FromArgb(6, 2, 3)))
                g.FillRectangle(brushCine, 0, h - franjaInferior, w, franjaInferior);

            using (SolidBrush brushTop = new SolidBrush(Color.FromArgb(20, 7, 10)))
                g.FillRectangle(brushTop, 2, 2, w - 4, 38);

            using (Pen penBorde = new Pen(sangreOscura, 2))
            using (Pen penLinea = new Pen(Color.FromArgb(110, 165, 20, 28), 1))
            using (Font fTop = new Font("Consolas", 9.5F, FontStyle.Bold))
            using (Brush bTop = new SolidBrush(Color.FromArgb(225, 165, 170)))
            {
                g.DrawRectangle(penBorde, 1, 1, w - 3, h - 3);
                g.DrawLine(penLinea, 2, 40, w - 2, 40);
                g.DrawLine(penLinea, 2, h - franjaInferior, w - 2, h - franjaInferior);
                g.DrawString("NEXUS-09 // CANAL DE EMERGENCIA ENCRIPTADO", fTop, bTop, 18, 12);
            }

            if (_alfaFlashSalida > 0)
            {
                using (SolidBrush flashBrush = new SolidBrush(Color.FromArgb(_alfaFlashSalida, 245, 248, 255)))
                {
                    g.FillRectangle(flashBrush, 0, 0, w, h);
                }
            }
        }

        private void PnlVisorSeñal_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color rojoSangre = Color.FromArgb(220, 45, 55);
            Color ambarAlerta = Color.FromArgb(255, 155, 35);

            int cx = pnlVisorSeñal.Width / 2;
            int cy = 122;
            int radio = 64;

            using (Pen pMarco = new Pen(Color.FromArgb(120, 175, 25, 34), 1))
            using (Pen pRadar = new Pen(Color.FromArgb(155, 210, 35, 45), 2))
            using (Pen pBarrido = new Pen(Color.FromArgb(230, 255, 65, 75), 2))
            using (Font fTitulo = new Font("Consolas", 8.5F, FontStyle.Bold))
            using (Brush bRojo = new SolidBrush(rojoSangre))
            using (Brush bAmbar = new SolidBrush(ambarAlerta))
            using (Brush bTexto = new SolidBrush(Color.FromArgb(215, 185, 190)))
            {
                g.DrawRectangle(pMarco, 0, 0, pnlVisorSeñal.Width - 1, pnlVisorSeñal.Height - 1);
                g.DrawString("TELEMETRÍA DE ESTACIÓN", fTitulo, bRojo, 16, 16);
                g.DrawLine(pMarco, 16, 36, pnlVisorSeñal.Width - 16, 36);

                g.DrawEllipse(pRadar, cx - radio, cy - radio, radio * 2, radio * 2);
                g.DrawEllipse(pMarco, cx - 36, cy - 36, 72, 72);
                g.DrawLine(pMarco, cx, cy - radio - 6, cx, cy + radio + 6);
                g.DrawLine(pMarco, cx - radio - 6, cy, cx + radio + 6, cy);

                int bx = cx + (int)(Math.Cos(anguloRadar) * radio);
                int by = cy + (int)(Math.Sin(anguloRadar) * radio);
                g.DrawLine(pBarrido, cx, cy, bx, by);

                using (SolidBrush bPunto = new SolidBrush(Color.FromArgb(255, 45, 55)))
                    g.FillEllipse(bPunto, cx + 18, cy - 30, 8, 8);

                g.DrawString("ESTADO NÚCLEO:", fTitulo, bTexto, 16, 214);
                g.DrawString("INESTABLE [CRÍTICO]", fTitulo, bAmbar, 16, 231);

                g.DrawString("AMENAZA ACTIVA:", fTitulo, bTexto, 16, 266);
                g.DrawString("DRONES DE PURGA", fTitulo, new SolidBrush(Color.FromArgb(255, 75, 85)), 16, 283);

                g.DrawString("BÓVEDA SQL:", fTitulo, bTexto, 16, 318);
                g.DrawString("ENLACE OPERATIVO", fTitulo, bRojo, 16, 335);
            }
        }

        private void FormNarrativa_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (tmrEscritura != null)
            {
                tmrEscritura.Stop();
                tmrEscritura.Dispose();
            }
            if (tmrRadar != null)
            {
                tmrRadar.Stop();
                tmrRadar.Dispose();
            }
            if (_tmrFlashSalida != null)
            {
                _tmrFlashSalida.Stop();
                _tmrFlashSalida.Dispose();
                _tmrFlashSalida = null;
            }
            _audioAmbiental?.DetenerConDesvanecimiento(250);
            _audioAmbiental = null;
        }
    }
}
