using modelos.conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modelos.Entidades
{
    public class ventas
    {
        private string nombre;
        private double precio;
        private int idVenta;
        private DateTime fecha;

        public string Nombre { get => nombre; set => nombre = value; }
        public double Precio { get => precio; set => precio = value; }
        public int IdVenta { get => idVenta; set => idVenta = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }

        public static DataTable verProducto()
        {
            SqlConnection sql = conexion.conexion.conectaDatabase();
            string comando = "select id,nombreVenta as Nombre,total as Precio,fecha as Fecha from ventas";
            SqlDataAdapter ad = new SqlDataAdapter(comando, sql);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            return dt;
        }

        public bool insertarProductos()
        {
            try
            {
                SqlConnection sql = conexion.conexion.conectaDatabase();
                string comando = @"insert into ventas (nombreVenta, total, fecha) values (@nombre,@total,@fecha)";
                SqlCommand cmd = new SqlCommand(comando, sql);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@total", precio);
                cmd.Parameters.AddWithValue("@fecha", fecha);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar datos: " + ex.Message, "Error al insertar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool eliminarProductos()
        {
            try
            {
                SqlConnection sql = conexion.conexion.conectaDatabase();
                string comando = @"delete from ventas where id = @id";
                SqlCommand cmd = new SqlCommand(comando, sql);
                cmd.Parameters.AddWithValue("@id", idVenta);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar datos: " + ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool actualizar()
        {
            try
            {
                SqlConnection sql = conexion.conexion.conectaDatabase();
                string comando = @"update ventas set nombreVenta = @nombre, total= @total, fecha = @fecha where id = @id ";
                SqlCommand cmd = new SqlCommand(comando, sql);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@total", precio);
                cmd.Parameters.AddWithValue("@fecha", fecha);
                cmd.Parameters.AddWithValue("@id", idVenta);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar datos: " + ex.Message, "Error al actualizar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }
    }
}
