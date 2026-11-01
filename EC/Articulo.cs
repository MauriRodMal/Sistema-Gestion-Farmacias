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
    public class Articulo
    {
        private string artCod;
        private string artNom;
        private string artTipo;
        private int artTam;
        private double artPre;
        private DateTime artFechVen;
        private Categoria artCatCod;

        [DisplayName("Codigo")]
        public string ArtCod
        {
            get { return artCod; }
            set { artCod = value; }
        }

        [DisplayName("Nombre")]
        public string ArtNom
        {
            get { return artNom; }
            set { artNom = value; }
        }
        [DisplayName("Presentación")]
        public string ArtTipo
        {
            get { return artTipo; }
            set { artTipo = value; }
        }
        [DisplayName("Tamaño")]
        public int ArtTam
        {
            get { return artTam; }
            set { artTam = value; }
        }

        [DisplayName("Precio")]
        public double ArtPre
        {
            get { return artPre; }
            set { artPre = value; }
        }

        [DisplayName("Vencimiento")]
        public DateTime ArtFechVen
        {
            get { return artFechVen; }
            set { artFechVen = value; }
        }

        [DisplayName("Categoria")]
        public Categoria ArtCatCod
        {
            get { return artCatCod; }
            set { artCatCod = value; }
        }
        public Articulo(string partCod, string partNom, string partTipo, int partTam, double partPre, DateTime partFechVen, Categoria partCatCod)
        {
            ArtCod = partCod;
            ArtNom = partNom;
            ArtTipo = partTipo;
            ArtTam = partTam;
            ArtPre = partPre;
            ArtFechVen = partFechVen;
            ArtCatCod = partCatCod;
        }
        public Articulo() { }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(this.ArtCod))
                throw new Exception("Debe ingresar el código de 10 caracteres alfanumericos.");

            if (!Regex.IsMatch(this.ArtCod.Trim(), @"^[A-Za-z0-9]{10}$"))
                throw new Exception("El código del artículo debe tener exactamente 10 caracteres alfanuméricos.");

            if (string.IsNullOrWhiteSpace(this.ArtNom))
                throw new Exception("Debe ingresar el nombre del artículo.");

            string nombre = this.ArtNom.Trim();

            if (nombre.Length > 50)
                throw new Exception("El nombre del artículo no puede superar los 50 caracteres.");

            if (!Regex.IsMatch(nombre, @"^[\p{L}\p{N}\s]+$"))
                throw new Exception("El nombre del artículo solo puede contener letras, números y espacios.");

            if (string.IsNullOrWhiteSpace(this.ArtTipo))
                throw new Exception("Debe seleccionar el tipo de presentación del artículo.");

            string tipo = this.ArtTipo.Trim().ToLower();

            if (tipo != "frasco" && tipo != "blíster" && tipo != "sobre" && tipo != "unidad")
                throw new Exception("El tipo de presentación debe ser Frasco, Blíster, Sobre o Unidad.");

            if (this.ArtTam <= 0)
                throw new Exception("El tamaño del artículo debe ser mayor que cero.");

            if (this.ArtPre <= 0)
                throw new Exception("El precio del artículo debe ser mayor que cero.");

            if (double.IsNaN(this.ArtPre) || double.IsInfinity(this.ArtPre))
                throw new Exception("El precio ingresado no es válido.");

            if (this.ArtFechVen.Date <= DateTime.Today)
                throw new Exception("La fecha de vencimiento debe ser posterior al día de hoy.");

            if (this.ArtCatCod == null)
                throw new Exception("Debe seleccionar una categoría para el artículo.");
        }

    }
}
