using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeDigital2025
{
    public partial class frmPedidos : Form
    {
        public frmPedidos()
        {
            InitializeComponent();

        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Pedido confirmado", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Vaciar los campos de texto
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";

        }
    }


}