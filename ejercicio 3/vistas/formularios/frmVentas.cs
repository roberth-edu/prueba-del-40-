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
using TextBox = System.Windows.Forms.TextBox;

namespace vistas.formularios
{
    public partial class frmVentas: Form
    {
        public frmVentas()
        {
            InitializeComponent();
        }

        private void frmVentas_Load(object sender, EventArgs e)
        {
            if (dgvProductos.Columns.Contains("id"))
            {
                dgvProductos.Columns["id"].Visible = false;
            }
            mostrar();
        }

        private void mostrar()
        {
            dgvProductos.DataSource = ventas.verProducto();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            DateTime fechaSeleccionada = dtpFecha.Value.Date;
            DateTime fechaActual = DateTime.Now.Date;

            if (fechaSeleccionada > fechaActual)
            {
                MessageBox.Show("La fecha seleccionada aún no ha llegado. Por favor, elija una fecha actual.", "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (fechaSeleccionada < fechaActual)
            {
                MessageBox.Show("La fecha seleccionada ya ha pasado. Por favor, elija una fecha actual.", "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("No dejes campos vacios");
                return;
            }
            ventas v = new ventas();
            v.Nombre = txtNombre.Text;
            v.Precio = double.Parse(txtPrecio.Text);
            v.Fecha = dtpFecha.Value;
            if (v.insertarProductos())
            {
               MessageBox.Show("Producto agregado correctamente");
               mostrar();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            ventas em = new ventas();
            if (dgvProductos.SelectedRows.Count > 0)
            {
                int idVenta = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["id"].Value);
                em.IdVenta = idVenta;

                DialogResult mensaje = MessageBox.Show("Seguro que quiere eliminar el empleado", "confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                mostrar();
                if (mensaje == DialogResult.Yes)
                {
                    if (em.eliminarProductos())
                    {
                        MessageBox.Show("empleado eliminado adecuadamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        mostrar();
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
                MessageBox.Show("Seleccione un empleado para eliminar");
            }
        }

        private void dgvProductos_DoubleClick(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dgvProductos.SelectedRows[0];
                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtPrecio.Text = fila.Cells["precio"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un producto para editar.");

            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            DateTime fechaSeleccionada = dtpFecha.Value.Date;
            DateTime fechaActual = DateTime.Now.Date;

            if (fechaSeleccionada > fechaActual)
            {
                MessageBox.Show("La fecha seleccionada aún no ha llegado. Por favor, elija una fecha actual.", "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (fechaSeleccionada < fechaActual)
            {
                MessageBox.Show("La fecha seleccionada ya ha pasado. Por favor, elija una fecha actual.", "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("No dejes campos vacios");
                return;
            }
            ventas m = new ventas();
            m.Nombre = txtNombre.Text;
            m.Precio = double.Parse(txtPrecio.Text);

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese un nombre para el producto.");
                return;

            }
            if (!double.TryParse(txtPrecio.Text, out double precio) || precio <= 0)
            {
                if (precio <= 0)
                {
                    MessageBox.Show("El precio debe ser mayor a 0",
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    return; // Detener la ejecución
                }
                MessageBox.Show("Por favor, ingrese un precio para el producto.");
                return;
            }
            if (dtpFecha.Value < DateTime.Today)
            {
                m.Fecha = dtpFecha.MinDate = DateTime.Today;
                MessageBox.Show("No se pueden seleccionar fechas pasadas");
            }
            else
            {
                m.Fecha = dtpFecha.MinDate = DateTime.Today;
            }
            m.IdVenta = int.Parse(dgvProductos.CurrentRow.Cells[0].Value.ToString());

            if (m.actualizar() == true)
            {
                MessageBox.Show("producto actualizado correctamente");
                mostrar();

            }
        }

        private void btnEscoger_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProductos.SelectedRows.Count == 0)
                {
                    MessageBox.Show("por favor seleccionar un producto");
                    return;
                }

                DataGridViewRow fila = dgvProductos.SelectedRows[0];

                if (fila.IsNewRow) return;

                object[] valores = new object[fila.Cells.Count];

                for (int i = 0; i < fila.Cells.Count; i++)
                {
                    valores[i] = fila.Cells[i].Value;
                }

                dgvVenta.Rows.Add(valores);
            }
            catch (Exception es)
            {

                MessageBox.Show("Error al agregar producto: " + es.Message);
            }
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            Dictionary<string, int> contador = new Dictionary<string, int>();


            if (dgvVenta.Rows.Count == 1)
            {
                MessageBox.Show("No hay productos para pagar.");
                return;
            }

            double total = 0;
            foreach (DataGridViewRow row in dgvVenta.Rows)
            {
                //sacar el precio y el nombre y la cantidad de veces que el nombre es usado, es nuestra mausqueramienta
                if (row.Cells["dgvPrecio"].Value != null && row.Cells["dgvNombre"].Value != null)
                {
                    string nombre = row.Cells["dgvNombre"].Value.ToString();
                    double precio = Convert.ToDouble(row.Cells["dgvPrecio"].Value);
                    total += precio;

                    if (contador.ContainsKey(nombre))
                    {
                        contador[nombre]++;
                    }
                    else
                    {
                        contador.Add(nombre, 1);
                    }

                }
            }
            //sacar favorito para esto es la mausqueramienta
            string favorito = "Ninguno";
            int maxVeces = 0;
            //foreach sirve para repasar todas las filas del datagrimview
            foreach (var producto in contador)
            {
                if (producto.Value > maxVeces)
                {
                    favorito = producto.Key;
                    maxVeces = producto.Value;
                }
            }


            txtTotal.Text = total.ToString("C2");
            datos.vendido += total;
            datos.favorito = favorito;

            
            MessageBox.Show("Total a pagar: " + total.ToString("C2"));
            datos.cliente++;

            dgvVenta.Rows.Clear();
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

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

            // Bloquear si ya hay 7 dígitos
            if (txtPrecio.Text.Length >= 7)
            {
                e.Handled = true;
            }


        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir teclas de control como Backspace
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permitir solo letras (mayúsculas y minúsculas)
            if (!char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
            if (txtNombre.Text.Length >= 15)
            {
                e.Handled = true;
            }
        }


    }
}
