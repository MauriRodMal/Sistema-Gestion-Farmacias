using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EC
{
    public class Venta
    {
        private int venNum;
        private DateTime venFec;
        private double venMon;
        private string venDir;
        private Cliente venCliCi;
        private Empleado venEmpUsu;
        private List<DetalleVenta> _listaDetVen;
        private List<HistoricoEstado> _listaHisEst;

        public int VenNum
        {
            get { return venNum; }
            set { venNum = value; }
        }

        public DateTime VenFec
        {
            get { return venFec; }
            set { venFec = value; }
        }

        public double VenMon
        {
            get { return venMon; }
            set { venMon = value; }
        }

        [DisplayName("Dirección de Entrega")]
        public string VenDir
        {
            get { return venDir; }
            set { venDir = value; }
        }

        public Cliente VenCliCi
        {
            get { return venCliCi; }
            set { venCliCi = value; }
        }

        public Empleado VenEmpUsu
        {
            get { return venEmpUsu; }
            set { venEmpUsu = value; }
        }

        public List<DetalleVenta> ListaDetVen
        {
            get { return _listaDetVen; }
            set { _listaDetVen = value; }
        }

        public List<HistoricoEstado> ListaHisEst
        {
            get { return _listaHisEst; }
            set { _listaHisEst = value; }
        }

        public Venta(int pNumVen, DateTime pvenFec, double pvenMon, string pvenDir, Cliente pvenCiCli, Empleado pvenEmpUsu, List<DetalleVenta> plistD, List<HistoricoEstado> plistH)
        {
            VenNum = pNumVen;
            VenFec = pvenFec;
            VenMon = pvenMon;
            VenDir = pvenDir;
            VenCliCi = pvenCiCli;
            VenEmpUsu = pvenEmpUsu;
            ListaDetVen = plistD;
            ListaHisEst = plistH;
        }

        public Venta() { }
        public void ValidarDireccion()
        {
            if (string.IsNullOrWhiteSpace(this.VenDir))
                throw new Exception("Debe ingresar la dirección de entrega.");

            if (!Regex.IsMatch(this.VenDir.Trim(), @"^[a-zA-Z0-9\s]{8,200}$"))
                throw new Exception("La dirección debe contener entre 8 y 200 caracteres y solo puede incluir letras, números y espacios.");
        }
        public void Validar()
        {
            if (this.VenMon <= 0)
                throw new Exception("El monto total de la venta debe ser mayor que cero.");

            ValidarDireccion();

            if (this.VenCliCi == null)
                throw new Exception("Debe seleccionar un cliente para la venta.");

            if (this.VenEmpUsu == null)
                throw new Exception("Debe asignar un empleado a la venta.");

            if (this.ListaDetVen == null || this.ListaDetVen.Count == 0)
                throw new Exception("La venta debe contener al menos un artículo.");

            foreach (DetalleVenta detalle in this.ListaDetVen)
            {
                if (detalle == null)
                    throw new Exception("La venta contiene un detalle inválido.");

                detalle.Validar();
            }

            if (this.ListaHisEst == null || this.ListaHisEst.Count == 0)
                throw new Exception("La venta debe tener al menos un registro de estado.");

            foreach (HistoricoEstado historico in this.ListaHisEst)
            {
                if (historico == null)
                    throw new Exception("La venta contiene un registro de estado inválido.");

                historico.Validar();
            }
        }
    }
}
