
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;
using System.Data;
using EC;

namespace Persistencia
{
    internal class PHistoricoEstado
    {
        internal static void AltaEstadoVenta(int pVenta, SqlTransaction pTransaccion)
        {
            SqlCommand comando = new SqlCommand("AltaEstadoVenta", pTransaccion.Connection);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@VenNum", pVenta);

            SqlParameter parametroR = new SqlParameter("@retorno", SqlDbType.Int);
            parametroR.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(parametroR);

            try
            {
                comando.Transaction = pTransaccion;
                comando.ExecuteNonQuery();

                int retorno = Convert.ToInt32(parametroR.Value);

                if (retorno == -1)
                    throw new Exception("No existe la venta para registrar su estado inicial.");
                else if (retorno == -2)
                    throw new Exception("No existe el estado inicial o ocurrió un error al registrarlo.");
                else if (retorno == -3)
                    throw new Exception("La venta ya tiene un historial de estados registrado.");
            }
            catch (Exception)
            {
                throw;
            }
        }

        internal List<HistoricoEstado> Listar(int pVen, Empleado empLogueado)
        {
            HistoricoEstado unaV;
            List<HistoricoEstado> lista = new List<HistoricoEstado>();

            SqlDataReader reader = null;

            SqlConnection conexion = new SqlConnection(Conexion.Cnn(empLogueado));
            SqlCommand comando = new SqlCommand("DetalleEstadoxVenta", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@VenNum", pVen);

            try
            {
                conexion.Open();
                reader = comando.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        unaV = new HistoricoEstado((DateTime)reader["fecha"], FabricaPersistencia.ObtenerPerEstado().BuscarEstado( (int)reader["VenEst"], empLogueado));
                        lista.Add(unaV);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                    reader.Close();

                conexion.Close();
            }

            return lista;
        }
    }
}
