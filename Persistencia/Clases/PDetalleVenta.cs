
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
    internal class PDetalleVenta
    {
        internal void AgregarDetVenta(int pVen, DetalleVenta pDetalleVenta, SqlTransaction pTransaccion)
        {
            SqlCommand comando = new SqlCommand("AltaDetalleVenta", pTransaccion.Connection);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@DetVenNum", pVen);
            comando.Parameters.AddWithValue("@DetVenArtCod", pDetalleVenta.DetVenArtCod.ArtCod);
            comando.Parameters.AddWithValue("@DetVenCant", pDetalleVenta.DetVenCant);

            SqlParameter parametroR = new SqlParameter("@retorno", SqlDbType.Int);
            parametroR.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(parametroR);

            try
            {
                comando.Transaction = pTransaccion;
                comando.ExecuteNonQuery();

                int retorno = Convert.ToInt32(parametroR.Value);

                if (retorno == -1)
                    throw new Exception("No existe la Venta");
                else if (retorno == -2)
                    throw new Exception("Ya existe el Detalle de Venta");
                else if (retorno == -3)
                    throw new Exception("No existe el Articulo");
                else if (retorno == -4)
                    throw new Exception("Ocurrio un error inesperado");
            }
            catch (Exception)
            {
                throw;
            }
        }
        internal List<DetalleVenta> Listar(int pVenNum, Empleado empLogueado)
        {
            DetalleVenta unDVen;
            List<DetalleVenta> lista = new List<DetalleVenta>();

            SqlDataReader lector = null;

            SqlConnection conexion = new SqlConnection(Conexion.Cnn(empLogueado));
            SqlCommand comando = new SqlCommand("DetalleDeVenta", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@VenNum", pVenNum);

            try
            {
                conexion.Open();
                lector = comando.ExecuteReader();

                if (lector.HasRows)
                {
                    while (lector.Read())
                    {
                        unDVen = new DetalleVenta((int)lector["DetVenCant"], PArticulo.GetInstancia().BuscarTodosLosArticulos((string)lector["DetVenArtCod"], empLogueado));
                        lista.Add(unDVen);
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
