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
    public partial class frmVentasEmple: Form
    {
        public frmVentasEmple()
        {
            InitializeComponent();
        }

        private void frmVentas_Load(object sender, EventArgs e)
        {
            mostrar();
        }

        private void mostrar()
        {
            dgvProductos.DataSource = ventas.verProducto();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

        }

        private void dgvProductos_DoubleClick(object sender, EventArgs e)
        {

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {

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
           TextBox txt = sender as TextBox;

            // Permitir teclas de control (Backspace, Delete, etc.)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permitir dígitos
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Permitir un solo punto decimal
            if (e.KeyChar == '.' && !txt.Text.Contains("."))
            {
                return;
            }

            // Bloquear cualquier otro carácter
            e.Handled = true;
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
        }


    }
}
