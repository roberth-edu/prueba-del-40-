using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modelos.Entidades
{
    public class Empleados
    {
        private string nombre;
        private string apellido;
        private string rol;
        private string telefono;
        private double salario;
        private DateTime fecha;
        private int idEmpleado;
        private string contraseña;

        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Rol { get => rol; set => rol = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public double Salario { get => salario; set => salario = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public int IdEmpleado { get => idEmpleado; set => idEmpleado = value; }
        public string Contraseña { get => contraseña; set => contraseña = value; }

        public static DataTable verEmpleado()
        {
            
            //comando para hacer que la lista empleados 
            SqlConnection sql = conexion.conexion.conectaDatabase();
            string comando = "select idUsuario,nombreUsuario as Nombre,apellidoUsuario as Apellido, nombreRol as Rol, telefonoUsuario as Telefono, salario as Salario,CONVERT(VARCHAR(20), contraseña) as Contraseña, fechaInicio as FechaContrato from Usuario " +
                " inner join Roles on Roles.idRol = Usuario.idRol";
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(comando,sql);
            DataTable dt = new DataTable();
            sqlDataAdapter.Fill(dt);
            return dt;
        }

        public bool Insertar()
        {
            try
            {
                //comando para insertar al mismo tiempo en diferentes roles 
                SqlConnection sql = conexion.conexion.conectaDatabase();
                string comando = @"insert into Roles (nombreRol) output inserted.idRol
                               values (@NombreRol)";
                int idRol;
                SqlCommand cmd = new SqlCommand(comando, sql);
                cmd.Parameters.AddWithValue("NombreRol", rol);
                idRol = (int)cmd.ExecuteScalar();

                string c = @"insert into Usuario(nombreUsuario, apellidoUsuario, idRol, telefonoUsuario, salario, fechaInicio, contraseña)
                output inserted.idUsuario
                values (@nombre, @apellido, @rol, @telefono, @salario, @fecha, @contrasena)";

                SqlCommand command = new SqlCommand(c, sql);
                command.Parameters.AddWithValue("@nombre", nombre);
                command.Parameters.AddWithValue("@apellido", apellido);
                command.Parameters.AddWithValue("@rol", idRol);
                command.Parameters.AddWithValue("@telefono", telefono);
                command.Parameters.AddWithValue("@salario", salario);
                command.Parameters.AddWithValue("@fecha", fecha);
                //encriptamos la contraseña


                byte[] contrasenaBytes = EncriptarSHA256Bytes(contraseña ?? "");
                command.Parameters.Add("@contrasena", SqlDbType.VarBinary, 32).Value = contrasenaBytes;

                idEmpleado = (int)command.ExecuteScalar();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar datos: " + ex.Message, "Error al insertar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private byte[] EncriptarSHA256Bytes(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(texto);
                return sha256.ComputeHash(inputBytes);
            }
        }

        public bool Login(string usuario, string contrasenaIngresada)
        {

            try
            {
                using (SqlConnection sql = conexion.conexion.conectaDatabase())
                {
                    string comando = "SELECT contraseña, nombreRol FROM Usuario inner join Roles on Roles.idRol = usuario.idRol WHERE nombreUsuario = @usuario";
                    using (SqlCommand cmd = new SqlCommand(comando, sql))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                return false; // usuario no encontrado

                            byte[] contrasenaEncriptadaBD = (byte[])reader["contraseña"];
                            string rol = reader["nombreRol"].ToString();

                            byte[] contrasenaIngresadaBytes = EncriptarSHA256Bytes(contrasenaIngresada ?? "");

                            if (contrasenaEncriptadaBD.SequenceEqual(contrasenaIngresadaBytes))
                            {
                                this.Rol = rol;
                                return true;    // login exitoso
                            }
                            else
                                return false;   // contraseña incorrecta
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al ingresar : " + ex.Message, "Error al ingresars", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }


        public bool EliminarEmpleado()
        {
            try
            {
                SqlConnection sql = conexion.conexion.conectaDatabase();
                string comando = @"delete from Roles where idRol = @idUsuario
                               delete from Usuario where idUsuario = @idUsuario";
                SqlCommand cmd = new SqlCommand(comando, sql);
                cmd.Parameters.AddWithValue("@idUsuario", idEmpleado);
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
                string comando = @"UPDATE Usuario SET 
                      nombreUsuario = @nombre, 
                      apellidoUsuario = @Apellido,
                      idRol = (SELECT TOP 1 idRol FROM Roles WHERE nombreRol = @rol),  
                      telefonoUsuario = @telefono, 
                      salario = @salario,
                      contraseña = @Contra,
                      fechaInicio = @fechaInicio 
                      WHERE idUsuario = @id";

                SqlCommand cmd = new SqlCommand(comando, sql);

                // Agregar todos los parámetros
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellido", apellido);
                cmd.Parameters.AddWithValue("@rol", rol);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@salario", salario);
                cmd.Parameters.AddWithValue("@fechaInicio", fecha);
                cmd.Parameters.AddWithValue("@id", idEmpleado);

                // Solo esto para la contraseña (encriptada)
                cmd.Parameters.Add("@Contra", SqlDbType.VarBinary, 32).Value =
                    EncriptarSHA256Bytes(contraseña ?? "");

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
