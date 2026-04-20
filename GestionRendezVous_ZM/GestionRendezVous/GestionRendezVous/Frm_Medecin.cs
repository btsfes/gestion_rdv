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
    public partial class Frm_Medecin : Form
    {
        public Frm_Medecin()
        {
            InitializeComponent();
        }
        int w0 = 1133, w1 = 563, h0 = 612, h1 = 276; 


        private void BTN_Annuler_Click(object sender, EventArgs e)
        {
            GB_Liste.Visible = true; GB_MAJ.Visible = false;

            this.ClientSize = new Size(w0, h0);
        }

        private void Frm_Medecin_Resize(object sender, EventArgs e)
        {
            //this.
        }

        private void BTN_Modifier_Click(object sender, EventArgs e)
        {
            this.ClientSize = new Size(w1, h1);
            GB_Liste.Visible = false; GB_MAJ.Visible = true;
            this.Refresh();
        }

        private void BTN_Fermer_Click(object sender, EventArgs e)
        {
                this.Dispose();
        }

        private void Frm_Medecin_Load(object sender, EventArgs e)
        {
            GB_Liste.Visible = true; GB_MAJ.Visible = false;
            this.ClientSize = new Size(w0, h0);
        }

        private void BTN_Nouveau_Click(object sender, EventArgs e)
        {
            this.ClientSize = new Size(w1, h1);
            GB_Liste.Visible=false;GB_MAJ.Visible=true;
            this.Refresh();
        }
    }
}
