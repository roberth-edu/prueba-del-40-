using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vistas.formularios
{
    public partial class frmPaginaPrincipalAlmacenista: Form
    {
        public frmPaginaPrincipalAlmacenista()
        {
            InitializeComponent();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            abrirForm(new frmInventarioAlmacenista());
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmPaginaPrincipal_Load(object sender, EventArgs e)
        {
            abrirForm(new frmBienvenidaAlmacenista());
        }
        #region " Metodos para abrir formularios"
        private Form activarForm = null;

        public void abrirForm(Form formularioPintar)
        {
            if (activarForm != null)
            {
                activarForm.Close();
            }
            activarForm = formularioPintar;
            formularioPintar.TopLevel = false;
            formularioPintar.FormBorderStyle = FormBorderStyle.None;
            formularioPintar.Dock = DockStyle.Fill;

            pnlPrincipal.Controls.Add(formularioPintar);
            formularioPintar.BringToFront();
            formularioPintar.Show();

        }
        #endregion

        private void btnVentas_Click(object sender, EventArgs e)
        {
            abrirForm(new frmVentas());
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            abrirForm(new frmAgregarProducto());
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            abrirForm(new frmEmpleado());
        }

        private void btnPaginaPrincipal_Click(object sender, EventArgs e)
        {
            abrirForm(new frmBienvenidaAlmacenista());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin frmLogin = new frmLogin();
            frmLogin.Show();
            this.Hide();

        }
    }
}
