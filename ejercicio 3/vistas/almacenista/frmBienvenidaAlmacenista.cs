using modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vistas
{
    public partial class frmBienvenidaAlmacenista: Form
    {
        public frmBienvenidaAlmacenista()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmBienvenida_Load(object sender, EventArgs e)
        {
            txtVendido.Text = datos.vendido.ToString("c2");
            txtFavorito.Text = datos.favorito.ToString();
            txtCliente.Text = datos.cliente.ToString();
        }
    }
}
