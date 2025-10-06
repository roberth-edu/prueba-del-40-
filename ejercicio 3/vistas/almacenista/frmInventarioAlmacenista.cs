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

namespace vistas.formularios
{
    public partial class frmInventarioAlmacenista: Form
    {
        public frmInventarioAlmacenista()
        {
            InitializeComponent();
        }

        private void frmInventario_Load(object sender, EventArgs e)
        {
            mostrarEmpleados();
        }
        private void mostrarEmpleados()
        {
            dgvProductos.DataSource = inventario.VerInventario();
            if (dgvProductos.Columns.Contains("Identificador"))
            {
                dgvProductos.Columns["Identificador"].Visible = false;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmAgregarProducto f = new frmAgregarProducto();
            f.Show();
            this.Hide();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (dgvProductos.Rows.Count == 1)
            {
                MessageBox.Show("No hay registros en la tabla");
            }
            sumarGastos();
            sumarCantidad();
        }

        private void sumarGastos()
        {
            double total = 0;
            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                total += Convert.ToDouble(row.Cells["Precio"].Value ?? 0) *
                         Convert.ToInt16(row.Cells["Cantidad"].Value ?? 0);

            }
            txtPrecio.Text = total.ToString("C2");
        }

        private void sumarCantidad()
        {
            double total = 0;
            foreach (DataGridViewRow item in dgvProductos.Rows)
            {
                total += Convert.ToInt16(item.Cells["Cantidad"].Value ?? 0);
            }
            txtCantidad.Text = total.ToString("");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            inventario empleados = new inventario();
            if (dgvProductos.SelectedRows.Count > 0)
            {
                int idInventario = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["identificador"].Value);
                empleados.IdInventario = idInventario;

                DialogResult mensaje = MessageBox.Show("Seguro que quiere eliminar el producto", "confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                mostrarEmpleados();
                if (mensaje == DialogResult.Yes)
                {
                    if (empleados.Eliminar())
                    {
                        MessageBox.Show("producto eliminado adecuadamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        mostrarEmpleados();
                    }

                }
                else
                {
                    MessageBox.Show("eliminacion cancelada", "aviso", MessageBoxButtons.OK);
                    return;
                }

            }
            else
            {
                MessageBox.Show("Seleccione un producto para eliminar");
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = inventario.buscar(txtBuscar.Text);

            }
            catch (Exception es)
            {

                MessageBox.Show("no la soca" + es);
            }
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir control keys como Backspace
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permitir dígitos
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Permitir solo un punto decimal
            if (e.KeyChar == '.' && !((sender as TextBox).Text.Contains(".")))
            {
                return;
            }

            // Si no cumple ninguna condición, bloquear el carácter
            e.Handled = true;
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir teclas de control como Backspace
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permitir solo dígitos del 0 al 9
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


    }
}
