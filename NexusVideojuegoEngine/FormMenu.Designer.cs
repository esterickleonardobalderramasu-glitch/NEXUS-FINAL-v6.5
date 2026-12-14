namespace NexusVideojuegoEngine
{
    partial class FormMenu
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(button4);
            pnlMenu.Controls.Add(button3);
            pnlMenu.Controls.Add(button2);
            pnlMenu.Controls.Add(button1);
            pnlMenu.Controls.Add(label1);
            pnlMenu.Location = new Point(1, -2);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(836, 523);
            pnlMenu.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(42, 32);
            label1.Name = "label1";
            label1.Size = new Size(578, 50);
            label1.TabIndex = 0;
            label1.Text = "DEAD SIGNAL: PROTOCOLO RIG";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(42, 174);
            button1.Name = "button1";
            button1.Size = new Size(251, 27);
            button1.TabIndex = 1;
            button1.Text = "Iniciar / Narrativa";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(42, 209);
            button2.Name = "button2";
            button2.Size = new Size(251, 27);
            button2.TabIndex = 2;
            button2.Text = "Registro";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(42, 244);
            button3.Name = "button3";
            button3.Size = new Size(251, 27);
            button3.TabIndex = 3;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(42, 279);
            button4.Name = "button4";
            button4.Size = new Size(251, 27);
            button4.TabIndex = 4;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(840, 520);
            Controls.Add(pnlMenu);
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "FormMenu";
            Text = "NEXUS-09 // Terminal de Acceso";
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlMenu;
        private Label label1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
    }
}
