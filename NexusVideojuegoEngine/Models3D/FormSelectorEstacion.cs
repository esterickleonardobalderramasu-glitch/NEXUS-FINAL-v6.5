#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
using NexusVideojuegoEngine.Models3D;

namespace NexusVideojuegoEngine
{
    public sealed class FormSelectorEstacion : Form
    {
        public TemaEstacion TemaSeleccionado { get; private set; }
        public Color? ColorNeonPersonalizado { get; private set; }
        public string? RutaObjBarricada { get; private set; }
        public string? RutaObjColumna { get; private set; }
        public string? RutaObjReactor { get; private set; }

        private readonly ComboBox _cmbTema;
        private readonly Panel _previewColor;

        public FormSelectorEstacion(TemaEstacion temaActual, Color colorNeonActual)
        {
            TemaSeleccionado = temaActual;

            Text = "NEXUS ENGINE // EDITOR DE ESTACIÓN 3D";
            Size = new Size(430, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(14, 17, 24);
            ForeColor = Color.White;
            Font = new Font("Consolas", 9.5f, FontStyle.Regular);

            var lblTitulo = new Label
            {
                Text = "ARQUITECTURA DE ESTACIÓN ESPACIAL",
                ForeColor = Color.FromArgb(255, 24, 52),
                Font = new Font("Consolas", 11f, FontStyle.Bold),
                Location = new Point(20, 18),
                AutoSize = true
            };

            var lblTema = new Label { Text = "Tema Estructural (C#):", Location = new Point(20, 56), AutoSize = true };
            _cmbTema = new ComboBox
            {
                Location = new Point(20, 78),
                Width = 370,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(24, 29, 40),
                ForeColor = Color.White
            };
            _cmbTema.Items.AddRange(new object[]
            {
                TemaEstacion.ObsidianaNeon,
                TemaEstacion.CrioLaboratorio,
                TemaEstacion.ReactorSolar,
                TemaEstacion.SectorInfestado
            });
            _cmbTema.SelectedItem = temaActual;

            var btnColor = new Button
            {
                Text = "Cambiar Color Neón...",
                Location = new Point(20, 118),
                Size = new Size(210, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 36, 48)
            };
            _previewColor = new Panel
            {
                Location = new Point(242, 118),
                Size = new Size(148, 30),
                BackColor = colorNeonActual,
                BorderStyle = BorderStyle.FixedSingle
            };
            btnColor.Click += (_, _) =>
            {
                using var dlg = new ColorDialog { Color = _previewColor.BackColor, FullOpen = true };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    ColorNeonPersonalizado = dlg.Color;
                    _previewColor.BackColor = dlg.Color;
                }
            };

            var lblObj = new Label
            {
                Text = "O reemplazar mallas con archivos .OBJ externos:",
                ForeColor = Color.Silver,
                Location = new Point(20, 165),
                AutoSize = true
            };

            var btnObjBarricada = CrearBotonObj("Cargar Barricada (.obj)", 192, path => RutaObjBarricada = path);
            var btnObjColumna = CrearBotonObj("Cargar Columna (.obj)", 228, path => RutaObjColumna = path);
            var btnObjReactor = CrearBotonObj("Cargar Reactor (.obj)", 264, path => RutaObjReactor = path);

            var btnAplicar = new Button
            {
                Text = "APLICAR CAMBIOS EN 3D",
                Location = new Point(20, 305),
                Size = new Size(370, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 24, 52),
                ForeColor = Color.White,
                Font = new Font("Consolas", 10f, FontStyle.Bold)
            };
            btnAplicar.Click += (_, _) =>
            {
                if (_cmbTema.SelectedItem is TemaEstacion t) TemaSeleccionado = t;
                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblTema, _cmbTema, btnColor, _previewColor,
                lblObj, btnObjBarricada, btnObjColumna, btnObjReactor, btnAplicar
            });
        }

        private Button CrearBotonObj(string texto, int top, Action<string> onSeleccionado)
        {
            var btn = new Button
            {
                Text = texto,
                Location = new Point(20, top),
                Size = new Size(370, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(26, 32, 44),
                TextAlign = ContentAlignment.MiddleLeft
            };
            btn.Click += (_, _) =>
            {
                using var ofd = new OpenFileDialog
                {
                    Filter = "Modelos 3D Wavefront (*.obj)|*.obj",
                    Title = texto
                };
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    onSeleccionado(ofd.FileName);
                    btn.Text = $"{texto} -> [OK: {System.IO.Path.GetFileName(ofd.FileName)}]";
                    btn.ForeColor = Color.LightGreen;
                }
            };
            return btn;
        }
    }
}