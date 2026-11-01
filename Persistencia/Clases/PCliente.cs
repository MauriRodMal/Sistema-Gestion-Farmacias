
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Data.SqlClient;
using System.Data;
using EC;

namespace Persistencia
{
    internal class PCliente : IPCliente
    {
        private static PCliente instancia = null;
        private PCliente() { }
        public static PCliente GetInstancia()
        {
            if (instancia == null)
                instancia = new PCliente();

            return instancia;
        }
        public void AgregarCliente(Cliente pCliente, Empleado empLogueado)
        {
            SqlConnection conexion = new SqlConnection(Conexion.Cnn(empLogueado));
            SqlCommand comando = new SqlCommand("AltaCliente", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@cliCi", pCliente.CliCi);
            comando.Parameters.AddWithValue("@nombre", pCliente.CliNom);
            comando.Parameters.AddWithValue("@clinumTar", pCliente.CliNumTar);
            comando.Parameters.AddWithValue("@telefono", pCliente.CliTel);

            SqlParameter parametroR = new SqlParameter("@retorno", SqlDbType.Int);
            parametroR.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(parametroR);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();

                int retorno = Convert.ToInt32(parametroR.Value);

                if (retorno == -1)
                    throw new Exception("Ya existe un cliente registrado con esa cédula.");
                else if (retorno == -2)
                    throw new Exception("Ocurrió un error al registrar el cliente. Intente nuevamente.");
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conexion.Close();
            }
        }

        public void ModificarCliente(Cliente pCliente, Empleado empLogueado)
        {
            SqlConnection conexion = new SqlConnection(Conexion.Cnn(empLogueado));
            SqlCommand comando = new SqlCommand("ModificarCliente", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@cliCi", pCliente.CliCi);
            comando.Parameters.AddWithValue("@nombre", pCliente.CliNom);
            comando.Parameters.AddWithValue("@clinumTar", pCliente.CliNumTar);
            comando.Parameters.AddWithValue("@telefono", pCliente.CliTel);

            SqlParameter parametroR = new SqlParameter("@retorno", SqlDbType.Int);
            parametroR.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(parametroR);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();

                int retorno = Convert.ToInt32(parametroR.Value);

                if (retorno == -1)
                    throw new Exception("No existe el cliente que intenta modificar.");
                else if (retorno == -2)
                    throw new Exception("Ocurrió un error al modificar el cliente. Intente nuevamente.");
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conexion.Close();
            }
        }

        public void EliminarCliente(string pCliente, Empleado empLogueado)
        {
            SqlConnection conexion = new SqlConnection(Conexion.Cnn(empLogueado));
            SqlCommand comando = new SqlCommand("EliminarCliente", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@cliCi", pCliente);

            SqlParameter parametroR = new SqlParameter("@retorno", SqlDbType.Int);
            parametroR.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(parametroR);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();

                int retorno = Convert.ToInt32(parametroR.Value);

                if (retorno == -1)
                    throw new Exception("No existe el cliente");
                else if (retorno == -2)
                    throw new Exception("No se puede eliminar el cliente porque tiene ventas asociadas");
                else if (retorno == -3)
                    throw new Exception("Ocurrió un error al eliminar el cliente");
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conexion.Close();
            }
        }

        public Cliente BuscarCliente(string pCliente, Empleado empLogueado)
        {
            Cliente unCli = null;

            SqlConnection conexion = new SqlConnection(Conexion.Cnn(empLogueado));
            SqlCommand comando = new SqlCommand("ConsultaCliente", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@cliCi", pCliente);

            SqlDataReader lector = null;

            try
            {
                conexion.Open();
                lector = comando.ExecuteReader();

                if (lector.HasRows)
                {
                    lector.Read();

                    unCli = new Cliente(pCliente, (string)lector["CliNom"], (string)lector["CliNumTar"], (string)lector["CliTel"]);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (lector != null && !lector.IsClosed)
                    lector.Close();

                conexion.Close();
            }

            return unCli;
        }

        public List<Cliente> Listar(Empleado empLogueado)
        {
            Cliente unCli = null;
            List<Cliente> lista = new List<Cliente>();

            SqlConnection conexion = new SqlConnection(Conexion.Cnn(empLogueado));
            SqlCommand comando = new SqlCommand("ListadoClientes", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            SqlDataReader lector = null;

            try
            {
                conexion.Open();
                lector = comando.ExecuteReader();

                if (lector.HasRows)
                {
                    while (lector.Read())
                    {
                        unCli = new Cliente((string)lector["CliCi"], (string)lector["CliNom"], (string)lector["CliNumTar"], (string)lector["CliTel"]);
                        lista.Add(unCli);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (lector != null && !lector.IsClosed)
                    lector.Close();

                conexion.Close();
            }

            return lista;
        }
    }
}
