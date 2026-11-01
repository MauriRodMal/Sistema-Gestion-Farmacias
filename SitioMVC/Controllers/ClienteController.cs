
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EC;
using Logica;

namespace SitioMVC.Controllers
{
    public class ClienteController : Controller
    {
        public ActionResult FormClienteListar(string nombre)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                List<Cliente> lista = FabricaLogica.GetLCliente().Listar(usuL);

                if (lista == null || lista.Count == 0)
                {
                    throw new Exception("No hay clientes activos");
                }

                if (!String.IsNullOrWhiteSpace(nombre))
                {
                    lista = (from unC in lista
                             where unC.CliNom != null &&
                                   unC.CliNom.Trim().ToLower().StartsWith(nombre.Trim().ToLower())
                             select unC).ToList();
                }

                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Cliente>());
            }
        }

        [HttpGet]
        public ActionResult FormAltaCliente()
        {
            if (Session["EmpLogueado"] == null)
            {
                return RedirectToAction("Ingresar", "Empleado");
            }

            return View();
        }

        [HttpPost]
        public ActionResult FormAltaCliente(Cliente C)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                if (C == null)
                {
                    throw new Exception("No se recibieron los datos del cliente.");
                }

                C.Validar();

                FabricaLogica.GetLCliente().AgregarCliente(C, usuL);

                return RedirectToAction("FormClienteListar", "Cliente");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(C ?? new Cliente());
            }
        }

        [HttpGet]
        public ActionResult FormModificarCliente(string CliCi)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Cliente C = FabricaLogica.GetLCliente().BuscarCliente(CliCi, usuL);

                if (C != null)
                {
                    return View(C);
                }

                throw new Exception("No existe el cliente");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Cliente());
            }
        }

        [HttpPost]
        public ActionResult FormModificarCliente(Cliente C)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                if (C == null)
                {
                    throw new Exception("No se recibieron los datos del cliente.");
                }

                C.Validar();

                FabricaLogica.GetLCliente().ModificarCliente(C, usuL);

                return RedirectToAction("FormClienteListar", "Cliente");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(C ?? new Cliente());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarCliente(string CliCi)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                if (string.IsNullOrWhiteSpace(CliCi))
                {
                    throw new Exception("Debe seleccionar un cliente");
                }

                FabricaLogica.GetLCliente().EliminarCliente(CliCi, usuL);

                TempData["Mensaje"] = "El cliente fue eliminado correctamente";
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                TempData["Mensaje"] = ex.Message;
            }

            return RedirectToAction("FormClienteListar", "Cliente");
        }

        [HttpGet]
        public ActionResult FormClienteBuscar(string CliCi)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Cliente c = FabricaLogica.GetLCliente().BuscarCliente(CliCi, usuL);

                if (c != null)
                {
                    return View(c);
                }

                throw new Exception("No existe el cliente");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Cliente());
            }
        }

        public ActionResult ListadoCompleto(string nombre)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                List<Cliente> listCli = FabricaLogica.GetLCliente().Listar(usuL);

                if (listCli == null || listCli.Count == 0)
                {
                    throw new Exception("No hay clientes para mostrar");
                }

                listCli = (from unC in listCli
                           orderby unC.CliNom
                           select unC).ToList();

                if (!String.IsNullOrWhiteSpace(nombre))
                {
                    listCli = (from unC in listCli
                               where unC.CliNom != null &&
                                     unC.CliNom.Trim().ToLower().StartsWith(nombre.Trim().ToLower())
                               select unC).ToList();
                }

                if (listCli.Count == 0)
                {
                    throw new Exception("No hay clientes con dicho nombre");
                }

                return View(listCli);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Cliente>());
            }
        }
    }
}
