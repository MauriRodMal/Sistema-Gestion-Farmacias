using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace EC
{
    public class Estado
    {
        private int estCod;
        private string estNom;

        public int EstCod
        {
            get { return estCod; }
            set { estCod = value; }
        }

        public string EstNom
        {
            get { return estNom; }
            set { estNom = value; }
        }

        public Estado(int pEstCod, string pEstNom)
        {
            EstCod = pEstCod;
            EstNom = pEstNom;
        }

        public Estado() { }

        public void Validar()
        {
            if (this.EstCod <= 0)
                throw new Exception("Error de Codigo de estado - Intente nuevamente");

            if (string.IsNullOrWhiteSpace(this.EstNom) || this.EstNom.Trim().Length > 30)
                throw new Exception("Error de Nombre de estado - Intente nuevamente");
        }
    }
}
