
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EC
{
    public class Cliente
    {
        private string cliCi;
        private string cliNom;
        private string cliNumTar;
        private string cliTel;

        [DisplayName("Cédula")]
        public string CliCi
        {
            get { return cliCi; }
            set { cliCi = value; }
        }

        [DisplayName("Nombre")]
        public string CliNom
        {
            get { return cliNom; }
            set { cliNom = value; }
        }

        [DisplayName("N. Tarjeta")]
        public string CliNumTar
        {
            get { return cliNumTar; }
            set { cliNumTar = value; }
        }

        [DisplayName("Teléfono")]
        public string CliTel
        {
            get { return cliTel; }
            set { cliTel = value; }
        }

        public Cliente(string pcliCi, string pcliNom, string pcliNumTar, string pcliTel)
        {
            CliCi = pcliCi;
            CliNom = pcliNom;
            CliNumTar = pcliNumTar;
            CliTel = pcliTel;
        }

        public Cliente() { }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(this.CliCi))
                throw new Exception("Debe ingresar la cédula del cliente.");

            if (!Regex.IsMatch(this.CliCi.Trim(), @"^(?:[1-6][0-9]{7}|[1-9][0-9]{6})$"))
                throw new Exception("La cédula debe tener entre 6 y 7 numeros.");

            if (string.IsNullOrWhiteSpace(this.CliNom))
                throw new Exception("Debe ingresar el nombre del cliente.");

            if (this.CliNom.Trim().Length > 50)
                throw new Exception("El nombre del cliente no puede superar los 50 caracteres.");

            if (string.IsNullOrWhiteSpace(this.CliNumTar))
                throw new Exception("Debe ingresar el número de tarjeta.");

            if (!Regex.IsMatch(this.CliNumTar.Trim(), @"^[0-9]{16}$"))
                throw new Exception("El número de tarjeta debe contener exactamente 16 dígitos.");

            if (string.IsNullOrWhiteSpace(this.CliTel))
                throw new Exception("Debe ingresar el teléfono del cliente.");

            if (!Regex.IsMatch(this.CliTel.Trim(), @"^(?:09[0-9]{7}|[24][0-9]{7})$"))
                throw new Exception("El teléfono debe tener un formato válido para Uruguay.");
        }
    }
}
