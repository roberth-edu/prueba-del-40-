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
     public class inventario
    {
        private string nombreProducto;
        private int stock;
        private double precio;
        private string proveedor;
        private int idInventario;
        private int cantidad;

        public string NombreProducto { get => nombreProducto; set => nombreProducto = value; }
        public int Stock { get => stock; set => stock = value; }
        public double Precio { get => precio; set => precio = value; }
        public string Proveedor { get => proveedor; set => proveedor = value; }
        public int IdInventario { get => idInventario; set => idInventario = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }

        public static DataTable VerInventario()
        {
            SqlConnection sql = conexion.conexion.conectaDatabase();
            string command = "select idInventario as identificador, nombreProducto as Producto, cantidadInventario as Cantidad, CostoUnitario as Precio, nombreProveedor as Proveedor from inventarios inner join Productos on Productos.idProducto = inventarios.idProducto" +
                "            inner join Proveedores on Proveedores.idProveedor = Productos.id_Proveedor";
            SqlDataAdapter adapter = new SqlDataAdapter(command, sql);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
            
        }

        public bool insertarInventario()
        {
            try
            {
                SqlConnection sql = conexion.conexion.conectaDatabase();
                string comando = @"insert into Proveedores(nombreProveedor)
                                output inserted.idProveedor
                                 values (@NombreProveedor)";
                int idProveedor;
                SqlCommand Command = new SqlCommand(comando, sql);
                Command.Parameters.AddWithValue("@NombreProveedor", proveedor);
                idProveedor = (int)Command.ExecuteScalar();

                string c = @"insert into productos (nombreProducto,CostoUnitario,id_Proveedor)
                        output inserted.idProducto
                        values (@NombreProductos, @Costo,@idProveedor)";
                int idProducto;
                SqlCommand sqlCommand = new SqlCommand(c, sql);
                sqlCommand.Parameters.AddWithValue("@NombreProductos", nombreProducto);
                sqlCommand.Parameters.AddWithValue("@Costo", precio);
                sqlCommand.Parameters.AddWithValue("@idProveedor", idProveedor);
                idProducto = (int)sqlCommand.ExecuteScalar();




                string cmd = @"insert into inventarios (cantidadInventario, idProducto)
                            output inserted.idInventario 
                             values ( @cantidadInventario, @idProducto)";
                using (SqlCommand sqlcom = new SqlCommand(cmd, sql))
                {
                    sqlcom.Parameters.AddWithValue("@cantidadInventario", cantidad);
                    sqlcom.Parameters.AddWithValue("@idProducto", idProducto);

                    IdInventario = (int)sqlcom.ExecuteScalar();
                    return true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar datos: " + ex.Message, "Error al insertar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
           
        }

        public bool Eliminar()
        {
            try
            {
                SqlConnection sql = conexion.conexion.conectaDatabase();
                string comando = @"delete from inventarios where idInventario = @idInventario
                               delete from productos where idProducto = @idInventario";
                SqlCommand cmd = new SqlCommand(comando, sql);
                cmd.Parameters.AddWithValue("@idInventario", idInventario);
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
                MessageBox.Show("Error al elimiar datos: " + ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable buscar( string termino)
        {
            SqlConnection sql = conexion.conexion.conectaDatabase();
            string comando = $"select idInventario as identificador, nombreProducto as producto, cantidadInventario as cantidad, CostoUnitario as precio, nombreProveedor " + 
                             $"from Productos " +
                             $"inner join inventarios on inventarios.idProducto = Productos.idProducto " +
                            $"inner join Proveedores on Proveedores.idProveedor = Productos.id_Proveedor "+
                            $"where Productos.nombreProducto like '%{termino}%'";
            SqlDataAdapter adapter = new SqlDataAdapter(comando,sql);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }

    }
}
