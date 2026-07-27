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
    public partial class frmContrasena : Form
    {
        public frmContrasena()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtContrasena.Text == "")
            {
                MessageBox.Show("Debe de ingresar contraseña.");
            }
            else if (txtContrasena.Text == "12345")
            {
                frmPrincipal frmPrincipal = new frmPrincipal();
                frmPrincipal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta.");
                txtContrasena.Clear();
            }
    }
}
