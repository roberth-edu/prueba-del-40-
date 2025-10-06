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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace vistas.formularios
{
    public partial class frmLogin: Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtNombre.Text;
            string contrasena = txtContraseña.Text;

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("No dejes campos sin llenar");
            }
            else
            {
                Empleados em = new Empleados();
                bool loginExitoso = em.Login(usuario, contrasena); // ← Cambia a bool

                if (loginExitoso)
                {
                    if (em.Rol == "Vendedor")
                    {
                        frmPaginaPrincipalEmple a = new frmPaginaPrincipalEmple ();
                        a.Show();
                        this.Hide();
                    }
                    else if (em.Rol == "Administrador")
                    {
                        frmPaginaPrincipal q = new frmPaginaPrincipal();
                        q.Show();
                        this.Hide();
                    }
                    else if (em.Rol == "Almacenista")
                    {
                        frmPaginaPrincipalAlmacenista a = new frmPaginaPrincipalAlmacenista();
                        a.Show();
                        this.Hide();

                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
        }
    }
}
