
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EC
{
    public class Categoria
    {
        private string catCod;
        private string catNom;

        [DisplayName("Codigo")]
        public string CatCod
        {
            get { return catCod; }
            set { catCod = value; }
        }

        [DisplayName("Nombre")]
        public string CatNom
        {
            get { return catNom; }
            set { catNom = value; }
        }

        public Categoria(string pcatCod, string pcatNom)
        {
            CatCod = pcatCod;
            CatNom = pcatNom;
        }

        public Categoria() { }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(this.CatCod))
                throw new Exception("Debe ingresar el código de la categoría.");

            string codigo = this.CatCod.Trim();

            if (!Regex.IsMatch(codigo, @"^[A-Za-z0-9]{6}$"))
                throw new Exception("El código de la categoría debe tener exactamente 6 caracteres alfanuméricos.");

            if (string.IsNullOrWhiteSpace(this.CatNom))
                throw new Exception("Debe ingresar el nombre de la categoría.");

            string nombre = this.CatNom.Trim();

            if (nombre.Length > 30)
                throw new Exception("El nombre de la categoría no puede superar los 30 caracteres.");
        }
    }
}
