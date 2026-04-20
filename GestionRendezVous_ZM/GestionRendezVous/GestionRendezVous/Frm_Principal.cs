using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionRendezVous
{
    public partial class Frm_Principal : Form
    {   
        public Frm_Principal()
        {
            InitializeComponent();
        }

        private void Mn_Quitter_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Voulez-vous vraiment quitter l'application ?",
                                 "Confirmation",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question,
                                 MessageBoxDefaultButton.Button2); 
            if (result == DialogResult.Yes)
            {
                Application.Exit(); 
            }
        }

        private void Mn_Medecin_Click(object sender, EventArgs e)
        {
            Frm_Medecin form = new Frm_Medecin();
            form.ShowDialog();
        }
    }
}
