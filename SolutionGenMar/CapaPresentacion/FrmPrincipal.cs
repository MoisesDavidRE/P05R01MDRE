using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

                private void camionesToolStripMenuItem_Click(object sender, EventArgs e)
                {
                    FrmCamiones FrmCamiones = new FrmCamiones();
                    FrmCamiones.MdiParent = this;
                    FrmCamiones.Show();
                }

                private void choferesToolStripMenuItem_Click(object sender, EventArgs e)
                {
                    FrmChoferes FrmChoferes = new FrmChoferes();
                    FrmChoferes.MdiParent = this;
                    FrmChoferes.Show();
                }

                private void rutasToolStripMenuItem_Click(object sender, EventArgs e)
                {
                    FrmRutas FrmRutas = new FrmRutas();
                    FrmRutas.MdiParent = this;
                    FrmRutas.Show();
                }

                private void salirToolStripMenuItem_Click(object sender, EventArgs e)
                {
                    Application.Exit();
                }
    }
}
