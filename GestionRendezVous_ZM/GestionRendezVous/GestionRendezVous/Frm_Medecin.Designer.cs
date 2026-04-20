namespace GestionRendezVous
{
    partial class Frm_Medecin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.GB_Liste = new System.Windows.Forms.GroupBox();
            this.TXT_Matricule_Recherche = new System.Windows.Forms.TextBox();
            this.TXT_Nom_Recherche = new System.Windows.Forms.TextBox();
            this.BTN_Fermer = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.DGV_Liste = new System.Windows.Forms.DataGridView();
            this.Col_Matricule = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Specialite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BTN_Rech = new System.Windows.Forms.Button();
            this.BTN_Suprimer = new System.Windows.Forms.Button();
            this.BTN_Imprimer = new System.Windows.Forms.Button();
            this.BTN_Modifier = new System.Windows.Forms.Button();
            this.BTN_Nouveau = new System.Windows.Forms.Button();
            this.GB_MAJ = new System.Windows.Forms.GroupBox();
            this.BTN_Rarcourir = new System.Windows.Forms.Button();
            this.cmb_Specialite = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TXT_Nom = new System.Windows.Forms.TextBox();
            this.TXT_Matricule = new System.Windows.Forms.TextBox();
            this.BTN_Valider = new System.Windows.Forms.Button();
            this.BTN_Annuler = new System.Windows.Forms.Button();
            this.GB_Liste.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Liste)).BeginInit();
            this.GB_MAJ.SuspendLayout();
            this.SuspendLayout();
            // 
            // GB_Liste
            // 
            this.GB_Liste.BackColor = System.Drawing.Color.SkyBlue;
            this.GB_Liste.Controls.Add(this.TXT_Matricule_Recherche);
            this.GB_Liste.Controls.Add(this.TXT_Nom_Recherche);
            this.GB_Liste.Controls.Add(this.BTN_Fermer);
            this.GB_Liste.Controls.Add(this.label2);
            this.GB_Liste.Controls.Add(this.label1);
            this.GB_Liste.Controls.Add(this.DGV_Liste);
            this.GB_Liste.Controls.Add(this.BTN_Rech);
            this.GB_Liste.Controls.Add(this.BTN_Suprimer);
            this.GB_Liste.Controls.Add(this.BTN_Imprimer);
            this.GB_Liste.Controls.Add(this.BTN_Modifier);
            this.GB_Liste.Controls.Add(this.BTN_Nouveau);
            this.GB_Liste.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GB_Liste.Location = new System.Drawing.Point(0, 0);
            this.GB_Liste.Name = "GB_Liste";
            this.GB_Liste.Size = new System.Drawing.Size(1133, 612);
            this.GB_Liste.TabIndex = 0;
            this.GB_Liste.TabStop = false;
            this.GB_Liste.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // TXT_Matricule_Recherche
            // 
            this.TXT_Matricule_Recherche.Location = new System.Drawing.Point(130, 41);
            this.TXT_Matricule_Recherche.Name = "TXT_Matricule_Recherche";
            this.TXT_Matricule_Recherche.Size = new System.Drawing.Size(295, 25);
            this.TXT_Matricule_Recherche.TabIndex = 11;
            // 
            // TXT_Nom_Recherche
            // 
            this.TXT_Nom_Recherche.Location = new System.Drawing.Point(523, 38);
            this.TXT_Nom_Recherche.Name = "TXT_Nom_Recherche";
            this.TXT_Nom_Recherche.Size = new System.Drawing.Size(302, 25);
            this.TXT_Nom_Recherche.TabIndex = 10;
            // 
            // BTN_Fermer
            // 
            this.BTN_Fermer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Fermer.Location = new System.Drawing.Point(1010, 544);
            this.BTN_Fermer.Name = "BTN_Fermer";
            this.BTN_Fermer.Size = new System.Drawing.Size(118, 32);
            this.BTN_Fermer.TabIndex = 9;
            this.BTN_Fermer.Text = "Fermer";
            this.BTN_Fermer.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(454, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 18);
            this.label2.TabIndex = 8;
            this.label2.Text = "Nom:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(36, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 18);
            this.label1.TabIndex = 7;
            this.label1.Text = "Matricule:";
            // 
            // DGV_Liste
            // 
            this.DGV_Liste.AllowUserToAddRows = false;
            this.DGV_Liste.AllowUserToDeleteRows = false;
            this.DGV_Liste.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_Liste.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.DGV_Liste.ColumnHeadersHeight = 29;
            this.DGV_Liste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Matricule,
            this.Col_Nom,
            this.Col_Specialite});
            this.DGV_Liste.Location = new System.Drawing.Point(0, 105);
            this.DGV_Liste.Name = "DGV_Liste";
            this.DGV_Liste.ReadOnly = true;
            this.DGV_Liste.RowHeadersWidth = 51;
            this.DGV_Liste.RowTemplate.Height = 24;
            this.DGV_Liste.Size = new System.Drawing.Size(986, 501);
            this.DGV_Liste.TabIndex = 6;
            // 
            // Col_Matricule
            // 
            this.Col_Matricule.HeaderText = "Matricule";
            this.Col_Matricule.MinimumWidth = 6;
            this.Col_Matricule.Name = "Col_Matricule";
            this.Col_Matricule.ReadOnly = true;
            this.Col_Matricule.Width = 125;
            // 
            // Col_Nom
            // 
            this.Col_Nom.HeaderText = "Nom & Prenom";
            this.Col_Nom.MinimumWidth = 6;
            this.Col_Nom.Name = "Col_Nom";
            this.Col_Nom.ReadOnly = true;
            this.Col_Nom.Width = 300;
            // 
            // Col_Specialite
            // 
            this.Col_Specialite.HeaderText = "Spécialité";
            this.Col_Specialite.MinimumWidth = 6;
            this.Col_Specialite.Name = "Col_Specialite";
            this.Col_Specialite.ReadOnly = true;
            this.Col_Specialite.Width = 150;
            // 
            // BTN_Rech
            // 
            this.BTN_Rech.BackgroundImage = global::GestionRendezVous.Properties.Resources.loupe1;
            this.BTN_Rech.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Rech.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Rech.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BTN_Rech.Location = new System.Drawing.Point(894, 22);
            this.BTN_Rech.Name = "BTN_Rech";
            this.BTN_Rech.Size = new System.Drawing.Size(73, 48);
            this.BTN_Rech.TabIndex = 4;
            this.BTN_Rech.UseVisualStyleBackColor = true;
            // 
            // BTN_Suprimer
            // 
            this.BTN_Suprimer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Suprimer.Location = new System.Drawing.Point(1010, 380);
            this.BTN_Suprimer.Name = "BTN_Suprimer";
            this.BTN_Suprimer.Size = new System.Drawing.Size(118, 32);
            this.BTN_Suprimer.TabIndex = 3;
            this.BTN_Suprimer.Text = "Suprimer";
            this.BTN_Suprimer.UseVisualStyleBackColor = true;
            // 
            // BTN_Imprimer
            // 
            this.BTN_Imprimer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Imprimer.Location = new System.Drawing.Point(1010, 300);
            this.BTN_Imprimer.Name = "BTN_Imprimer";
            this.BTN_Imprimer.Size = new System.Drawing.Size(118, 32);
            this.BTN_Imprimer.TabIndex = 2;
            this.BTN_Imprimer.Text = "Imprimer";
            this.BTN_Imprimer.UseVisualStyleBackColor = true;
            // 
            // BTN_Modifier
            // 
            this.BTN_Modifier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Modifier.Location = new System.Drawing.Point(1010, 244);
            this.BTN_Modifier.Name = "BTN_Modifier";
            this.BTN_Modifier.Size = new System.Drawing.Size(118, 32);
            this.BTN_Modifier.TabIndex = 1;
            this.BTN_Modifier.Text = "Modifier";
            this.BTN_Modifier.UseVisualStyleBackColor = true;
            this.BTN_Modifier.Click += new System.EventHandler(this.BTN_Modifier_Click);
            // 
            // BTN_Nouveau
            // 
            this.BTN_Nouveau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Nouveau.Location = new System.Drawing.Point(1010, 180);
            this.BTN_Nouveau.Name = "BTN_Nouveau";
            this.BTN_Nouveau.Size = new System.Drawing.Size(118, 32);
            this.BTN_Nouveau.TabIndex = 0;
            this.BTN_Nouveau.Text = "Nouveau";
            this.BTN_Nouveau.UseVisualStyleBackColor = true;
            this.BTN_Nouveau.Click += new System.EventHandler(this.BTN_Nouveau_Click);
            // 
            // GB_MAJ
            // 
            this.GB_MAJ.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.GB_MAJ.Controls.Add(this.BTN_Rarcourir);
            this.GB_MAJ.Controls.Add(this.cmb_Specialite);
            this.GB_MAJ.Controls.Add(this.label5);
            this.GB_MAJ.Controls.Add(this.label3);
            this.GB_MAJ.Controls.Add(this.label4);
            this.GB_MAJ.Controls.Add(this.TXT_Nom);
            this.GB_MAJ.Controls.Add(this.TXT_Matricule);
            this.GB_MAJ.Controls.Add(this.BTN_Valider);
            this.GB_MAJ.Controls.Add(this.BTN_Annuler);
            this.GB_MAJ.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GB_MAJ.Location = new System.Drawing.Point(0, 0);
            this.GB_MAJ.Name = "GB_MAJ";
            this.GB_MAJ.Size = new System.Drawing.Size(563, 276);
            this.GB_MAJ.TabIndex = 16;
            this.GB_MAJ.TabStop = false;
            this.GB_MAJ.Visible = false;
            this.GB_MAJ.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // BTN_Rarcourir
            // 
            this.BTN_Rarcourir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Rarcourir.Location = new System.Drawing.Point(451, 113);
            this.BTN_Rarcourir.Name = "BTN_Rarcourir";
            this.BTN_Rarcourir.Size = new System.Drawing.Size(54, 29);
            this.BTN_Rarcourir.TabIndex = 17;
            this.BTN_Rarcourir.Text = "...";
            this.BTN_Rarcourir.UseVisualStyleBackColor = true;
            // 
            // cmb_Specialite
            // 
            this.cmb_Specialite.FormattingEnabled = true;
            this.cmb_Specialite.Location = new System.Drawing.Point(143, 112);
            this.cmb_Specialite.Name = "cmb_Specialite";
            this.cmb_Specialite.Size = new System.Drawing.Size(284, 25);
            this.cmb_Specialite.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 121);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 18);
            this.label5.TabIndex = 15;
            this.label5.Text = "Spécialité:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(55, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 18);
            this.label3.TabIndex = 12;
            this.label3.Text = "Nom:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(37, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 18);
            this.label4.TabIndex = 13;
            this.label4.Text = "Matricule:";
            // 
            // TXT_Nom
            // 
            this.TXT_Nom.Location = new System.Drawing.Point(143, 70);
            this.TXT_Nom.Name = "TXT_Nom";
            this.TXT_Nom.Size = new System.Drawing.Size(302, 24);
            this.TXT_Nom.TabIndex = 14;
            // 
            // TXT_Matricule
            // 
            this.TXT_Matricule.Location = new System.Drawing.Point(143, 31);
            this.TXT_Matricule.Name = "TXT_Matricule";
            this.TXT_Matricule.Size = new System.Drawing.Size(193, 24);
            this.TXT_Matricule.TabIndex = 12;
            // 
            // BTN_Valider
            // 
            this.BTN_Valider.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Valider.Location = new System.Drawing.Point(283, 181);
            this.BTN_Valider.Name = "BTN_Valider";
            this.BTN_Valider.Size = new System.Drawing.Size(118, 32);
            this.BTN_Valider.TabIndex = 12;
            this.BTN_Valider.Text = "Valider";
            this.BTN_Valider.UseVisualStyleBackColor = true;
            // 
            // BTN_Annuler
            // 
            this.BTN_Annuler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Annuler.Location = new System.Drawing.Point(428, 181);
            this.BTN_Annuler.Name = "BTN_Annuler";
            this.BTN_Annuler.Size = new System.Drawing.Size(118, 32);
            this.BTN_Annuler.TabIndex = 13;
            this.BTN_Annuler.Text = "Annuler";
            this.BTN_Annuler.UseVisualStyleBackColor = true;
            // 
            // Frm_Medecin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(1133, 612);
            this.ControlBox = false;
            this.Controls.Add(this.GB_MAJ);
            this.Controls.Add(this.GB_Liste);
            this.Name = "Frm_Medecin";
            this.Text = "Gestion des Medecins";
            this.Resize += new System.EventHandler(this.Frm_Medecin_Resize);
            this.GB_Liste.ResumeLayout(false);
            this.GB_Liste.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Liste)).EndInit();
            this.GB_MAJ.ResumeLayout(false);
            this.GB_MAJ.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GB_Liste;
        private System.Windows.Forms.TextBox TXT_Matricule_Recherche;
        private System.Windows.Forms.TextBox TXT_Nom_Recherche;
        private System.Windows.Forms.Button BTN_Fermer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DGV_Liste;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Matricule;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Specialite;
        private System.Windows.Forms.Button BTN_Rech;
        private System.Windows.Forms.Button BTN_Suprimer;
        private System.Windows.Forms.Button BTN_Imprimer;
        private System.Windows.Forms.Button BTN_Modifier;
        private System.Windows.Forms.Button BTN_Nouveau;
        private System.Windows.Forms.GroupBox GB_MAJ;
        private System.Windows.Forms.Button BTN_Rarcourir;
        private System.Windows.Forms.ComboBox cmb_Specialite;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TXT_Nom;
        private System.Windows.Forms.TextBox TXT_Matricule;
        private System.Windows.Forms.Button BTN_Valider;
        private System.Windows.Forms.Button BTN_Annuler;
    }
}