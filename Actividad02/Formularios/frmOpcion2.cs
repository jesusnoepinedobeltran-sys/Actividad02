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
    public partial class frmOpcion2 : Form
    {
        public frmOpcion2()
        {
            InitializeComponent();
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            int resultado;
            Clases.clsOpcion2 clsOpcion2 = new Clases.clsOpcion2();
            resultado = clsOpcion2.Multiplicar(int.Parse(txtNumero1.Text), int.Parse(txtNumero2.Text));
            txtResultado.Text = resultado.ToString();
        }
    }
}
