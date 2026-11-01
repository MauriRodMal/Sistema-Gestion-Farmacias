using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EC;
namespace Persistencia
{
    internal class Conexion
    {
        internal static string Cnn(Empleado empleado = null)
        {
            return "Data Source=localhost; Initial Catalog=ProyectoFinal2024; Integrated Security=true";
        }
    }
}
