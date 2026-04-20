namespace GestionRendezVous
{
    partial class Frm_Principal
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Principal));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.Mn_Medecin = new System.Windows.Forms.ToolStripMenuItem();
            this.Mn_Patient = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.Mn_RendezVous = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.Mn_Specialite = new System.Windows.Forms.ToolStripMenuItem();
            this.Mn_Imprimer = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.Mn_Quitter = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.Mn_Aider = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.Mn_APropos = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenu,
            this.helpMenu});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip.Size = new System.Drawing.Size(632, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // fileMenu
            // 
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Mn_Medecin,
            this.Mn_Patient,
            this.toolStripSeparator3,
            this.Mn_RendezVous,
            this.toolStripSeparator4,
            this.Mn_Specialite,
            this.Mn_Imprimer,
            this.toolStripSeparator5,
            this.Mn_Quitter});
            this.fileMenu.ImageTransparentColor = System.Drawing.SystemColors.ActiveBorder;
            this.fileMenu.Name = "fileMenu";
            this.fileMenu.Size = new System.Drawing.Size(54, 20);
            this.fileMenu.Text = "&Fichier";
            // 
            // Mn_Medecin
            // 
            this.Mn_Medecin.ImageTransparentColor = System.Drawing.Color.Black;
            this.Mn_Medecin.Name = "Mn_Medecin";
            this.Mn_Medecin.Size = new System.Drawing.Size(184, 26);
            this.Mn_Medecin.Text = "&Medecin ...";
            this.Mn_Medecin.Click += new System.EventHandler(this.Mn_Medecin_Click);
            // 
            // Mn_Patient
            // 
            this.Mn_Patient.ImageTransparentColor = System.Drawing.Color.Black;
            this.Mn_Patient.Name = "Mn_Patient";
            this.Mn_Patient.Size = new System.Drawing.Size(184, 26);
            this.Mn_Patient.Text = "&Patient ...";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(181, 6);
            // 
            // Mn_RendezVous
            // 
            this.Mn_RendezVous.ImageTransparentColor = System.Drawing.Color.Black;
            this.Mn_RendezVous.Name = "Mn_RendezVous";
            this.Mn_RendezVous.Size = new System.Drawing.Size(184, 26);
            this.Mn_RendezVous.Text = "&Rendez-Vous ...";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(181, 6);
            // 
            // Mn_Specialite
            // 
            this.Mn_Specialite.Name = "Mn_Specialite";
            this.Mn_Specialite.Size = new System.Drawing.Size(184, 26);
            this.Mn_Specialite.Text = " &Spécialité ...";
            // 
            // Mn_Imprimer
            // 
            this.Mn_Imprimer.Image = ((System.Drawing.Image)(resources.GetObject("Mn_Imprimer.Image")));
            this.Mn_Imprimer.ImageTransparentColor = System.Drawing.Color.Black;
            this.Mn_Imprimer.Name = "Mn_Imprimer";
            this.Mn_Imprimer.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.Mn_Imprimer.Size = new System.Drawing.Size(184, 26);
            this.Mn_Imprimer.Text = "&Imprimer";
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(181, 6);
            // 
            // Mn_Quitter
            // 
            this.Mn_Quitter.Name = "Mn_Quitter";
            this.Mn_Quitter.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.Mn_Quitter.Size = new System.Drawing.Size(184, 26);
            this.Mn_Quitter.Text = "&Quitter";
            this.Mn_Quitter.Click += new System.EventHandler(this.Mn_Quitter_Click);
            // 
            // helpMenu
            // 
            this.helpMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Mn_Aider,
            this.toolStripSeparator8,
            this.Mn_APropos});
            this.helpMenu.Name = "helpMenu";
            this.helpMenu.Size = new System.Drawing.Size(43, 20);
            this.helpMenu.Text = "&Aide";
            // 
            // Mn_Aider
            // 
            this.Mn_Aider.Image = ((System.Drawing.Image)(resources.GetObject("Mn_Aider.Image")));
            this.Mn_Aider.ImageTransparentColor = System.Drawing.Color.Black;
            this.Mn_Aider.Name = "Mn_Aider";
            this.Mn_Aider.Size = new System.Drawing.Size(184, 26);
            this.Mn_Aider.Text = "&Index ...";
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(181, 6);
            // 
            // Mn_APropos
            // 
            this.Mn_APropos.Name = "Mn_APropos";
            this.Mn_APropos.Size = new System.Drawing.Size(184, 26);
            this.Mn_APropos.Text = "&À propos de ...";
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 431);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(632, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(27, 17);
            this.toolStripStatusLabel.Text = "État";
            // 
            // Frm_Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(632, 453);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "Frm_Principal";
            this.Text = "Gestion et Planification des rendez-vous";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolStripMenuItem Mn_APropos;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem Mn_Medecin;
        private System.Windows.Forms.ToolStripMenuItem Mn_Patient;
        private System.Windows.Forms.ToolStripMenuItem Mn_RendezVous;
        private System.Windows.Forms.ToolStripMenuItem Mn_Specialite;
        private System.Windows.Forms.ToolStripMenuItem Mn_Imprimer;
        private System.Windows.Forms.ToolStripMenuItem Mn_Quitter;
        private System.Windows.Forms.ToolStripMenuItem helpMenu;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem Mn_Aider;
    }
}



