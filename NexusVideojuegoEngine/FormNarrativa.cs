using System;
using System.Drawing;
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

        private bool arrastrando = false;
        private Point puntoInicioArrastre = Point.Empty;

        private readonly string textoNarrativa =
            "[SEÑAL DE SOCORRO INTERCEPTADA // FRECUENCIA 404.9 MHz]\n" +
            "[ORIGEN: ESTACIÓN DE INGENIERÍA ORBITAL AEGIS-7 // SECTOR NEXUS-09]\n" +
            "========================================================================\n\n" +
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

        private void ConstruirInterfazNarrativa()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(920, 560);
            this.BackColor = Color.FromArgb(10, 15, 22);
            this.DoubleBuffered = true;

            foreach (Control c in this.Controls)
                c.Visible = false;

            // Encabezado principal
            lblTitulo = new Label
            {
                Text = "TERMINAL DE MANDO // TRANSMISIÓN INTERCEPTADA",
                Font = new Font("Consolas", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 175, 40),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 48)
            };
            this.Controls.Add(lblTitulo);

            lblSubtitulo = new Label
            {
                Text = "ENLACE ENCRIPTADO — ESTACIÓN ORBITAL AEGIS-7 // CUBIERTA DE CONTENCIÓN",
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 225, 210),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(30, 78)
            };
            this.Controls.Add(lblSubtitulo);

            // Visor táctico derecho (Telemetría de señal)
            pnlVisorSeñal = new Panel
            {
                Size = new Size(210, 360),
                Location = new Point(682, 110),
                BackColor = Color.FromArgb(14, 22, 32)
            };
            pnlVisorSeñal.Paint += PnlVisorSeñal_Paint;
            this.Controls.Add(pnlVisorSeñal);

            // Consola de texto con efecto máquina de escribir
            rtbBitacora = new RichTextBox
            {
                Size = new Size(636, 360),
                Location = new Point(28, 110),
                BackColor = Color.FromArgb(12, 18, 26),
                ForeColor = Color.FromArgb(0, 240, 175),
                Font = new Font("Consolas", 10.5F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            this.Controls.Add(rtbBitacora);

            // Botón omitir animación
            btnOmitir = new Button
            {
                Text = "DECODIFICAR TODO [>>]",
                Size = new Size(220, 42),
                Location = new Point(28, 490),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(22, 30, 42),
                ForeColor = Color.FromArgb(180, 210, 220),
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOmitir.FlatAppearance.BorderColor = Color.FromArgb(80, 130, 150);
            btnOmitir.FlatAppearance.BorderSize = 1;
            btnOmitir.Click += (s, e) => CompletarTextoInmediato();
            this.Controls.Add(btnOmitir);

            // Botón iniciar despliegue
            btnContinuar = new Button
            {
                Text = "INICIAR DESPLIEGUE TÁCTICO",
                Size = new Size(260, 42),
                Location = new Point(632, 490),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(14, 52, 58),
                ForeColor = Color.FromArgb(0, 255, 220),
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnContinuar.FlatAppearance.BorderColor = Color.FromArgb(0, 240, 210);
            btnContinuar.FlatAppearance.BorderSize = 1;
            btnContinuar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 85, 90);
            btnContinuar.Click += (s, e) =>
            {
                tmrEscritura.Stop();
                this.DialogResult = DialogResult.OK;
                this.Close();
            };
            this.Controls.Add(btnContinuar);

            // Timer de escritura progresiva
            tmrEscritura = new System.Windows.Forms.Timer { Interval = 14 };
            tmrEscritura.Tick += TmrEscritura_Tick;
            tmrEscritura.Start();

            // Dibujo HUD y arrastre de ventana
            this.Paint += FormNarrativa_Paint;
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

        private void TmrEscritura_Tick(object? sender, EventArgs e)
        {
            if (indiceCaracter < textoNarrativa.Length)
            {
                int paso = Math.Min(3, textoNarrativa.Length - indiceCaracter);
                rtbBitacora.AppendText(textoNarrativa.Substring(indiceCaracter, paso));
                indiceCaracter += paso;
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
        }

        private void FormNarrativa_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color cian = Color.FromArgb(0, 230, 210);

            using (SolidBrush brushTop = new SolidBrush(Color.FromArgb(16, 24, 34)))
                g.FillRectangle(brushTop, 0, 0, this.Width, 34);

            using (Pen penBorde = new Pen(cian, 2))
            using (Pen penLinea = new Pen(Color.FromArgb(90, 0, 230, 210), 1))
            using (Font fTop = new Font("Consolas", 9F, FontStyle.Bold))
            using (Brush bTop = new SolidBrush(Color.FromArgb(170, 230, 235)))
            {
                g.DrawRectangle(penBorde, 1, 1, this.Width - 3, this.Height - 3);
                g.DrawLine(penLinea, 0, 34, this.Width, 34);
                g.DrawString("NEXUS-09 // CANAL DE EMERGENCIA ENCRIPTADO", fTop, bTop, 14, 9);
            }
        }

        private void PnlVisorSeñal_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color cian = Color.FromArgb(0, 230, 210);
            Color ambar = Color.FromArgb(255, 175, 40);

            using (Pen pMarco = new Pen(Color.FromArgb(100, 0, 230, 210), 1))
            using (Pen pRadar = new Pen(Color.FromArgb(140, 0, 240, 210), 2))
            using (Font fTitulo = new Font("Consolas", 8.5F, FontStyle.Bold))
            using (Font fDato = new Font("Consolas", 8F, FontStyle.Regular))
            using (Brush bCian = new SolidBrush(cian))
            using (Brush bAmbar = new SolidBrush(ambar))
            using (Brush bTexto = new SolidBrush(Color.FromArgb(180, 215, 225)))
            {
                g.DrawRectangle(pMarco, 0, 0, pnlVisorSeñal.Width - 1, pnlVisorSeñal.Height - 1);
                g.DrawString("TELEMETRÍA DE ESTACIÓN", fTitulo, bCian, 14, 14);
                g.DrawLine(pMarco, 14, 34, 194, 34);

                // Radar orbital estilizado
                g.DrawEllipse(pRadar, 45, 52, 120, 120);
                g.DrawEllipse(pMarco, 70, 77, 70, 70);
                g.DrawLine(pMarco, 105, 46, 105, 178);
                g.DrawLine(pMarco, 39, 112, 171, 112);

                using (SolidBrush bPunto = new SolidBrush(Color.FromArgb(255, 70, 80)))
                    g.FillEllipse(bPunto, 126, 84, 8, 8);

                g.DrawString("ESTADO NÚCLEO:", fTitulo, bTexto, 14, 195);
                g.DrawString("INESTABLE [CRÍTICO]", fTitulo, bAmbar, 14, 212);

                g.DrawString("AMENAZA ACTIVA:", fTitulo, bTexto, 14, 242);
                g.DrawString("DRONES DE PURGA", fTitulo, new SolidBrush(Color.FromArgb(255, 85, 95)), 14, 259);

                g.DrawString("BÓVEDA SQL:", fTitulo, bTexto, 14, 289);
                g.DrawString("ENLACE OPERATIVO", fTitulo, bCian, 14, 306);
            }
        }
    }
}