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
    public partial class frmAgregarProducto : Form
    {
        public frmAgregarProducto()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtPrecio.Text) || string.IsNullOrWhiteSpace(txtProveedor.Text) || string.IsNullOrWhiteSpace(txtstock.Text))
            {
                MessageBox.Show("No dejes campos vacios");
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Ingresar nombre valido");
                    return;
                }

                if (!int.TryParse(txtstock.Text, out int cantidad))
                {
                    MessageBox.Show("ingresar una cantidad valida");
                    return;
                }
                if (!double.TryParse(txtPrecio.Text, out double precio))
                {
                    MessageBox.Show("Ingresar un precio valido");
                    return;
                }
                if (string.IsNullOrEmpty(txtProveedor.Text))
                {
                    MessageBox.Show("ingresar un nombre valido para el proveedor");
                    return;
                }

                inventario i = new inventario();
                i.NombreProducto = txtNombre.Text;
                i.Precio = double.Parse(txtPrecio.Text);
                i.Cantidad = int.Parse(txtstock.Text);
                i.Proveedor = txtProveedor.Text;
                if (i.insertarInventario())
                {
                    MessageBox.Show("Producto agregado correctamente");
                    txtNombre.Text = "";
                    txtPrecio.Text = "";
                    txtProveedor.Text = "";
                    txtstock.Text = "";

                }
                else
                {
                    MessageBox.Show("Tiren paro");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar datos: " + ex.Message, "Error al insertar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


        }

        private void txtstock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            // Permitir solo dígitos y tecla de control (como backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (txtstock.Text.Length >= 20)
            {
                e.Handled = true;
            }
        }
        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            // Bloquear si no es un número
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Bloquear si ya hay 10 dígitos
            if (txtPrecio.Text.Length >= 7)
            {
                e.Handled = true;
            }
        }
        private void txtProveedor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            // Permitir solo letras y teclas de control (como backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla si no es letra
            }
            if (txtProveedor.Text.Length >= 20)
            {
                e.Handled = true;
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            // Permitir solo letras y teclas de control (como backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla si no es letra
            }
            if (txtNombre.Text.Length >= 20)
            {
                e.Handled = true;
            }
        }
    }
}
