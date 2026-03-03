namespace WinFormsApp1
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            opcionToolStripMenuItem = new ToolStripMenuItem();
            subOpcionToolStripMenuItem = new ToolStripMenuItem();
            abritToolStripMenuItem = new ToolStripMenuItem();
            clonarRepositorioToolStripMenuItem = new ToolStripMenuItem();
            ventanaDelInicioToolStripMenuItem = new ToolStripMenuItem();
            opcion2ToolStripMenuItem = new ToolStripMenuItem();
            opcion3ToolStripMenuItem = new ToolStripMenuItem();
            opcion4ToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.Left;
            menuStrip1.Items.AddRange(new ToolStripItem[] { opcionToolStripMenuItem, opcion2ToolStripMenuItem, opcion3ToolStripMenuItem, opcion4ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(73, 450);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // opcionToolStripMenuItem
            // 
            opcionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { subOpcionToolStripMenuItem, abritToolStripMenuItem, clonarRepositorioToolStripMenuItem, ventanaDelInicioToolStripMenuItem });
            opcionToolStripMenuItem.Name = "opcionToolStripMenuItem";
            opcionToolStripMenuItem.Size = new Size(60, 19);
            opcionToolStripMenuItem.Text = "Opcion";
            // 
            // subOpcionToolStripMenuItem
            // 
            subOpcionToolStripMenuItem.Name = "subOpcionToolStripMenuItem";
            subOpcionToolStripMenuItem.Size = new Size(172, 22);
            subOpcionToolStripMenuItem.Text = "Nuevo";
            subOpcionToolStripMenuItem.Click += subOpcionToolStripMenuItem_Click;
            // 
            // abritToolStripMenuItem
            // 
            abritToolStripMenuItem.Name = "abritToolStripMenuItem";
            abritToolStripMenuItem.Size = new Size(172, 22);
            abritToolStripMenuItem.Text = "Abrir";
            // 
            // clonarRepositorioToolStripMenuItem
            // 
            clonarRepositorioToolStripMenuItem.Name = "clonarRepositorioToolStripMenuItem";
            clonarRepositorioToolStripMenuItem.Size = new Size(172, 22);
            clonarRepositorioToolStripMenuItem.Text = "Clonar Repositorio";
            // 
            // ventanaDelInicioToolStripMenuItem
            // 
            ventanaDelInicioToolStripMenuItem.Name = "ventanaDelInicioToolStripMenuItem";
            ventanaDelInicioToolStripMenuItem.Size = new Size(172, 22);
            ventanaDelInicioToolStripMenuItem.Text = "Ventana del Inicio";
            // 
            // opcion2ToolStripMenuItem
            // 
            opcion2ToolStripMenuItem.Name = "opcion2ToolStripMenuItem";
            opcion2ToolStripMenuItem.Size = new Size(60, 19);
            opcion2ToolStripMenuItem.Text = "Opcion 2";
            // 
            // opcion3ToolStripMenuItem
            // 
            opcion3ToolStripMenuItem.Name = "opcion3ToolStripMenuItem";
            opcion3ToolStripMenuItem.Size = new Size(60, 19);
            opcion3ToolStripMenuItem.Text = "Opcion 3";
            // 
            // opcion4ToolStripMenuItem
            // 
            opcion4ToolStripMenuItem.Name = "opcion4ToolStripMenuItem";
            opcion4ToolStripMenuItem.Size = new Size(60, 19);
            opcion4ToolStripMenuItem.Text = "Opcion 4";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem opcionToolStripMenuItem;
        private ToolStripMenuItem opcion2ToolStripMenuItem;
        private ToolStripMenuItem opcion3ToolStripMenuItem;
        private ToolStripMenuItem opcion4ToolStripMenuItem;
        private ToolStripMenuItem subOpcionToolStripMenuItem;
        private ToolStripMenuItem abritToolStripMenuItem;
        private ToolStripMenuItem clonarRepositorioToolStripMenuItem;
        private ToolStripMenuItem ventanaDelInicioToolStripMenuItem;
    }
}
