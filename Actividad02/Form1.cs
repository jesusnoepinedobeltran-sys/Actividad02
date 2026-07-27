using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad02
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void opción1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formularios.frmOpcion1 frmOpcion1 = new Formularios.frmOpcion1();
            frmOpcion1.Show();
        }

        private void opción2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formularios.frmOpcion2 frmopcion2 = new Formularios.frmOpcion2();
            frmopcion2.Show();
        }
    }
}
