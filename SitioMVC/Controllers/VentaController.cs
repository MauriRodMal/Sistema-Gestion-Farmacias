
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using EC;
using Logica;

namespace SitioMVC.Controllers
{
    public class VentaController : Controller
    {
        private void CargarListaClientes(Empleado usuL, string clienteSeleccionado = null)
        {
            List<Cliente> listCliente = FabricaLogica.GetLCliente().Listar(usuL);

            if (listCliente == null)
                listCliente = new List<Cliente>();

            Session["ListCliente"] = listCliente;

            ViewBag.ListaCliente = new SelectList(listCliente, "CliCi", "CliNom", clienteSeleccionado);
        }

        private void CargarListaArticulos(Empleado usuL, string articuloSeleccionado = null)
        {
            List<Articulo> listArticulos = FabricaLogica.GetLArticulo().Listar(usuL);

            if (listArticulos == null)
                listArticulos = new List<Articulo>();

            ViewBag.ListaArticulos = new SelectList(listArticulos, "ArtCod", "ArtNom", articuloSeleccionado);
        }

        [HttpGet]
        public ActionResult FormAgregarVenta()
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                CargarListaClientes(usuL);

                return View();
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                    return RedirectToAction("Ingresar", "Empleado");

                ViewBag.Mensaje = ex.Message;
                ViewBag.ListaCliente = new SelectList(new List<Cliente>(), "CliCi", "CliNom");

                return View();
            }
        }

        [HttpPost]
        public ActionResult FormAgregarVenta(Venta venta, string SeleccionCliente)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                if (venta == null)
                    throw new Exception("No se recibieron los datos de la venta");

                venta.ValidarDireccion();

                if (string.IsNullOrWhiteSpace(SeleccionCliente))
                    throw new Exception("Debe seleccionar un cliente para la venta.");

                Cliente cliente = FabricaLogica.GetLCliente().BuscarCliente(SeleccionCliente, usuL);

                if (cliente == null)
                    throw new Exception("El cliente seleccionado no existe o no está disponible.");

                Estado estado = FabricaLogica.GetLEstado().BuscarEstado(1, usuL);

                if (estado == null)
                    throw new Exception("No existe el estado inicial de la venta");

                venta.VenEmpUsu = usuL;
                venta.VenCliCi = cliente;

                venta.ListaHisEst = new List<HistoricoEstado>
                {
                    new HistoricoEstado(DateTime.Now, estado)
                };

                venta.ListaDetVen = new List<DetalleVenta>();

                Session["Venta"] = venta;

                return RedirectToAction("FormAgregarDetalleVenta", "Venta");
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                    return RedirectToAction("Ingresar", "Empleado");

                ViewBag.Mensaje = ex.Message;

                Empleado usuL = (Empleado)Session["EmpLogueado"];

                try
                {
                    CargarListaClientes(usuL, SeleccionCliente);
                }
                catch (Exception)
                {
                    ViewBag.ListaCliente = new SelectList(new List<Cliente>(), "CliCi", "CliNom");
                }

                return View(venta);
            }
        }

        [HttpGet]
        public ActionResult FormAgregarDetalleVenta()
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                Venta venta = Session["Venta"] as Venta;

                if (venta == null)
                    return RedirectToAction("FormAgregarVenta", "Venta");

                CargarListaArticulos(usuL);

                return View();
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                    return RedirectToAction("Ingresar", "Empleado");

                ViewBag.Mensaje = ex.Message;
                ViewBag.ListaArticulos = new SelectList(new List<Articulo>(), "ArtCod", "ArtNom");

                return View();
            }
        }

        [HttpPost]
        public ActionResult FormAgregarDetalleVenta(DetalleVenta detVenta, string CodArt)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                Venta venta = Session["Venta"] as Venta;

                if (venta == null)
                    return RedirectToAction("FormAgregarVenta", "Venta");

                if (detVenta == null)
                    throw new Exception("No se recibieron los datos del detalle");

                if (string.IsNullOrWhiteSpace(CodArt))
                    throw new Exception("Debe seleccionar un artículo");

                Articulo articulo = FabricaLogica.GetLArticulo().BuscarArticulo(CodArt, usuL);

                if (articulo == null)
                    throw new Exception("No existe el artículo seleccionado");

                detVenta.DetVenArtCod = articulo;

                detVenta.Validar();

                if (venta.ListaDetVen == null)
                    venta.ListaDetVen = new List<DetalleVenta>();

                DetalleVenta detalleExistente =
                    venta.ListaDetVen.FirstOrDefault(a => a != null && a.DetVenArtCod != null && a.DetVenArtCod.ArtCod == CodArt);

                if (detalleExistente != null)
                {
                    int cantidadAnterior = detalleExistente.DetVenCant;

                    detalleExistente.DetVenCant += detVenta.DetVenCant;

                    try
                    {
                        detalleExistente.Validar();
                    }
                    catch
                    {
                        detalleExistente.DetVenCant = cantidadAnterior;
                        throw;
                    }
                }
                else
                {
                    venta.ListaDetVen.Add(detVenta);
                }

                Session["Venta"] = venta;

                return RedirectToAction("FormAgregarDetalleVenta", "Venta");
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                    return RedirectToAction("Ingresar", "Empleado");

                if (!(Session["Venta"] is Venta))
                    return RedirectToAction("FormAgregarVenta", "Venta");

                ViewBag.Mensaje = ex.Message;

                Empleado usuL = (Empleado)Session["EmpLogueado"];

                try
                {
                    CargarListaArticulos(usuL, CodArt);
                }
                catch (Exception)
                {
                    ViewBag.ListaArticulos = new SelectList(new List<Articulo>(), "ArtCod", "ArtNom");
                }

                return View(detVenta);
            }
        }

        [HttpGet]
        public ActionResult AgregarVenta()
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                Venta venta = Session["Venta"] as Venta;

                if (venta == null)
                    throw new Exception("No hay una venta en proceso");

                if (venta.ListaDetVen == null ||
                    venta.ListaDetVen.Count == 0)
                {
                    throw new Exception("Debe agregar al menos un artículo");
                }

                double total = 0;

                foreach (DetalleVenta dventa in venta.ListaDetVen)
                {
                    if (dventa == null || dventa.DetVenArtCod == null)
                        throw new Exception("Hay un detalle de venta inválido");

                    total += dventa.DetVenCant
                           * dventa.DetVenArtCod.ArtPre;
                }

                venta.VenEmpUsu = usuL;
                venta.VenMon = total;

                venta.Validar();

                FabricaLogica.GetLVenta().AgregarVenta(venta, usuL);

                Session["Venta"] = null;

                return RedirectToAction("FormAltaExito", "Venta");
            }
            catch (Exception ex)
            {
                Session["ErrorFactura"] = ex.Message;

                return RedirectToAction("FormAltaError", "Venta");
            }
        }

        public ActionResult FormAltaExito()
        {
            return View();
        }

        public ActionResult FormAltaError()
        {
            ViewBag.Mensaje = Session["ErrorFactura"] as string ?? "Ocurrió un error al registrar la venta";

            return View();
        }

        public ActionResult FormVentasListar(string FechVen, string estado)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                List<Estado> listaEstados = FabricaLogica.GetLEstado().Listar(usuL);

                if (listaEstados == null)
                    listaEstados = new List<Estado>();

                ViewBag.Estado = new SelectList(listaEstados, "EstCod", "EstNom", estado);

                List<Venta> lista = FabricaLogica.GetLVenta().Listar(usuL);

                if (lista == null)
                    lista = new List<Venta>();

                Session["Venta"] = lista;

                if (!string.IsNullOrWhiteSpace(FechVen))
                {
                    DateTime fecha;

                    if (!DateTime.TryParse(FechVen, out fecha))
                        throw new Exception("La fecha ingresada no es válida");

                    lista = lista.Where(v => v.VenFec.Date == fecha.Date).ToList();
                }

                if (!string.IsNullOrWhiteSpace(estado))
                {
                    int codigoEstado;

                    if (!int.TryParse(estado, out codigoEstado))
                        throw new Exception("El estado seleccionado no es válido");

                    lista = lista.Where(v => v.ListaHisEst != null && v.ListaHisEst.LastOrDefault() != null && v.ListaHisEst.LastOrDefault().VenEst != null && v.ListaHisEst.LastOrDefault().VenEst.EstCod == codigoEstado).ToList();
                }

                if (lista.Count == 0)
                    ViewBag.Mensaje = "No hay ventas que coincidan con los filtros";

                return View(lista);
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                    return RedirectToAction("Ingresar", "Empleado");

                ViewBag.Mensaje = ex.Message;
                ViewBag.Estado = new SelectList(new List<Estado>(), "EstCod", "EstNom");

                return View(new List<Venta>());
            }
        }

        public ActionResult CambiarEstado(int VenNum)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                List<Venta> listVenta = FabricaLogica.GetLVenta().Listar(usuL);

                if (listVenta == null)
                    throw new Exception("No se pudieron consultar las ventas");

                Venta unaVent = listVenta.FirstOrDefault(unaV => unaV.VenNum == VenNum);

                if (unaVent == null)
                    throw new Exception("La venta seleccionada no existe o no está disponible.");

                HistoricoEstado ultimoHistorico = unaVent.ListaHisEst != null ? unaVent.ListaHisEst.LastOrDefault() : null;

                if (ultimoHistorico == null || ultimoHistorico.VenEst == null)
                {
                    throw new Exception("La venta no tiene un estado válido registrado.");
                }

                int ultimoEstado = ultimoHistorico.VenEst.EstCod;

                if (ultimoEstado >= 4)
                    throw new Exception("La venta ya se encuentra en su estado final.");

                int sigEstado = ultimoEstado + 1;

                Estado estado = FabricaLogica.GetLEstado().BuscarEstado(sigEstado, usuL);

                if (estado == null)
                    throw new Exception("No existe el siguiente estado");

                HistoricoEstado agregaEstado = new HistoricoEstado(DateTime.Now, estado);

                unaVent.ListaHisEst.Add(agregaEstado);

                FabricaLogica.GetLVenta().CambiarEstadoVen(unaVent, usuL);

                TempData["Mensaje"] = "El estado de la venta fue actualizado";
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                    return RedirectToAction("Ingresar", "Empleado");

                TempData["Mensaje"] = ex.Message;
            }

            return RedirectToAction("FormVentasListar", "Venta");
        }

        public ActionResult VentasCli(string CliCi)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                Cliente cli = FabricaLogica.GetLCliente().BuscarCliente(CliCi, usuL);

                if (cli == null)
                    throw new Exception("No existe el cliente seleccionado");

                List<Venta> listaVen = FabricaLogica.GetLVenta().Listar(usuL);

                if (listaVen == null)
                    listaVen = new List<Venta>();

                listaVen = listaVen.Where(unaV => unaV.VenCliCi != null && unaV.VenCliCi.CliCi == cli.CliCi).OrderBy(unaV => unaV.VenFec).ToList();

                if (listaVen.Count == 0)
                    ViewBag.Mensaje = "No hay ventas para mostrar";

                return View(listaVen);
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                    return RedirectToAction("Ingresar", "Empleado");

                ViewBag.Mensaje = ex.Message;
                return View(new List<Venta>());
            }
        }

        public ActionResult VentasArt(string ArtCod)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                    return RedirectToAction("Ingresar", "Empleado");

                Articulo art = FabricaLogica.GetLArticulo().BuscarArticulo(ArtCod, usuL);

                if (art == null)
                    throw new Exception("No existe el artículo seleccionado");

                List<Venta> listaVen = FabricaLogica.GetLVenta().Listar(usuL);

                if (listaVen == null)
                    listaVen = new List<Venta>();

                listaVen = listaVen.Where(unaV => unaV.ListaDetVen != null && unaV.ListaDetVen.Any(unA => unA != null && unA.DetVenArtCod != null && unA.DetVenArtCod.ArtCod == art.ArtCod)).OrderBy(unaV => unaV.VenFec).ToList();

                if (listaVen.Count == 0)
                    ViewBag.Mensaje = "No hay ventas para mostrar";

                return View(listaVen);
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                    return RedirectToAction("Ingresar", "Empleado");

                ViewBag.Mensaje = ex.Message;
                return View(new List<Venta>());
            }
        }
    }
}
