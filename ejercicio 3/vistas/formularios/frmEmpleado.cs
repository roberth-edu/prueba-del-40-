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
    public partial class frmEmpleado: Form
    {
        public frmEmpleado()
        {
            InitializeComponent();
        }

        private void frmEmpleado_Load(object sender, EventArgs e)
        {
            MostrarEmpleado();
        }

        private void MostrarEmpleado()
        {
            dgvEmpleado.DataSource = Empleados.verEmpleado();
            if (dgvEmpleado.Columns.Contains("idUsuario"))
            {
                dgvEmpleado.Columns["idUsuario"].Visible = false;
            }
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
            if (txtTelefono.Text.Length != 8 || !long.TryParse(txtTelefono.Text, out _))
            {
                MessageBox.Show("Teléfono debe ser un número válido de 8 dígitos");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text)|| string.IsNullOrWhiteSpace(txtApellido.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text) || string.IsNullOrWhiteSpace(txtSalario.Text) || string.IsNullOrWhiteSpace(cbRol.Text))
            {
                MessageBox.Show("No deje campos vacios");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Ingrese el apellido del empleado");
                return;
            }
            if (!double.TryParse(txtSalario.Text, out double salario ))
            {

            }

            if (string.IsNullOrEmpty(txtTelefono.Text))
            {
                MessageBox.Show("Teléfono debe ser un número válido");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Ingrese una contraseña");
                return;
            }

            if (string.IsNullOrEmpty(cbRol.Text))
            {
                MessageBox.Show("ingresar un rol para empleado");
                return;
            }

            Empleados em = new Empleados();
            em.Nombre = txtNombre.Text;
            em.Apellido = txtApellido.Text;
            em.Telefono = txtTelefono.Text;
            em.Salario = double.Parse(txtSalario.Text);
            em.Rol = cbRol.Text;
            em.Fecha = dtpFecha.Value;
            em.Contraseña = txtContraseña.Text;
            if (em.Insertar())
            {
                MessageBox.Show("empleado agregado correctamente");
                MostrarEmpleado();
                txtNombre.Text = "";
                txtApellido.Text = "";
                txtSalario.Text = "";
                txtTelefono.Text = "";
                cbRol.Text = "";
            }
            else
            {
                MessageBox.Show("Error al agregar empleado");
                return;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Empleados em = new Empleados();
            if (dgvEmpleado.SelectedRows.Count > 0)
            {
                int idInventario = Convert.ToInt32(dgvEmpleado.SelectedRows[0].Cells["idUsuario"].Value);
                em.IdEmpleado = idInventario;

                DialogResult mensaje = MessageBox.Show("Seguro que quiere eliminar el empleado", "confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                MostrarEmpleado();
                if (mensaje == DialogResult.Yes)
                {
                    if (em.EliminarEmpleado())
                    {
                        MessageBox.Show("empleado eliminado adecuadamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MostrarEmpleado();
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

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            DateTime fechaSeleccionada = dtpFecha.Value.Date;
            DateTime fechaActual = DateTime.Now.Date;

            if (fechaSeleccionada > fechaActual)
            {
                MessageBox.Show("La fecha seleccionada aún no ha llegado. Por favor, elija una fecha pasada.", "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text) || string.IsNullOrWhiteSpace(txtSalario.Text) || string.IsNullOrWhiteSpace(cbRol.Text))
            {
                MessageBox.Show("No deje campos vacios");
                return;
            }
            if (txtTelefono.Text.Length != 8 || !long.TryParse(txtTelefono.Text, out _))
            {
                MessageBox.Show("Teléfono debe ser un número válido de 8 dígitos");
                return;
            }
            if (dgvEmpleado.SelectedRows.Count > 0)
            {
                int idPersona = Convert.ToInt32(dgvEmpleado.SelectedRows[0].Cells["idUsuario"].Value);
                Empleados empleado = new Empleados()
                {
                    IdEmpleado = idPersona,
                    Nombre = txtNombre.Text,
                    Telefono = txtTelefono.Text,
                    Apellido = txtApellido.Text,
                    Salario = double.Parse(txtSalario.Text),
                    Fecha = dtpFecha.Value,
                    Contraseña = txtContraseña.Text,
                    Rol = cbRol.Text

                };
                if (dtpFecha.Value < DateTime.Today)
                {
                    empleado.Fecha = dtpFecha.MinDate = DateTime.Today;
                    MessageBox.Show("no ingresar fechas pasadas");
                    return;
                }
                if (empleado.actualizar())
                {
                    MessageBox.Show("Empleado actualizado exitosamente");
                    MostrarEmpleado();
                }
                else
                {
                    MessageBox.Show("Error al actualizar empleado");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un empleado para actualizar");
            }
        }

        private void dgvEmpleado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmpleado.SelectedRows.Count > 0)
            {
                txtNombre.Text = dgvEmpleado.SelectedRows[0].Cells["Nombre"].Value.ToString();
                cbRol.Text = dgvEmpleado.SelectedRows[0].Cells["Rol"].Value.ToString();
                txtTelefono.Text = dgvEmpleado.SelectedRows[0].Cells["Telefono"].Value.ToString();
                txtApellido.Text = dgvEmpleado.SelectedRows[0].Cells["Apellido"].Value.ToString();
                txtSalario.Text = dgvEmpleado.SelectedRows[0].Cells["Salario"].Value.ToString();
                txtContraseña.Text = dgvEmpleado.SelectedRows[0].Cells["Contraseña"].Value.ToString();

            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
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
            
            if (txtNombre.Text.Length >= 15)
            {
                e.Handled = true;
            }
        }
        private void txtSalario_KeyPress(object sender, KeyPressEventArgs e)
        {

            // Permitir teclas de control como backspace
            if (char.IsControl(e.KeyChar))
                return;

            // Bloquear si no es un número
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Bloquear si ya hay 10 dígitos
            if (txtSalario.Text.Length >= 15)
            {
                e.Handled = true;
            }
        }

        private void txtApellido_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla si no es letra
            }

            if (txtApellido.Text.Length >= 15)
            {
                e.Handled = true;
            }
        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (txtContraseña.Text.Length >= 32)
            {
                e.Handled = true;
            }

        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            // Bloquear si no es un número
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            // Bloquear si ya hay 8 dígitos
            if (txtTelefono.Text.Length >= 8)
            {
                e.Handled = true;
            }
        }
    }
}
