using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad02.Formularios
{
    public partial class frmOpcion1 : Form
    {
        public frmOpcion1()
        {
            InitializeComponent();
        }

        private void btnSaludar_Click(object sender, EventArgs e)
        {
            Clases.clsopcion1 Opcion1 = new Clases.clsopcion1();
            string MiSaludo = Opcion1.Saludar(txtNombre.Text);
            MessageBox.Show(MiSaludo);
        }
    }
}
