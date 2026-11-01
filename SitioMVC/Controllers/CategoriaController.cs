
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EC;
using Logica;

namespace SitioMVC.Controllers
{
    public class CategoriaController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult FormCategoriaListar(Categoria C)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                List<Categoria> _lista = FabricaLogica.GetLCategoria().Listar(usuL);

                if (_lista != null && _lista.Count >= 1)
                {
                    return View(_lista);
                }
                else
                {
                    throw new Exception("No hay categorías para mostrar.");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Categoria>());
            }
        }

        [HttpGet]
        public ActionResult FormCategoriaNuevo()
        {
            if (Session["EmpLogueado"] == null)
            {
                return RedirectToAction("Ingresar", "Empleado");
            }

            return View();
        }

        [HttpPost]
        public ActionResult FormCategoriaNuevo(Categoria C)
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
                    throw new Exception("No se recibieron los datos de la categoría.");
                }

                C.Validar();
                FabricaLogica.GetLCategoria().AgregarCategoria(C, usuL);
                return RedirectToAction("FormCategoriaListar", "Categoria");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(C ?? new Categoria());
            }
        }

        [HttpGet]
        public ActionResult FormCategoriasModificar(string CatCod)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Categoria categoria = FabricaLogica.GetLCategoria().BuscarCategoria(CatCod, usuL);

                if (categoria != null)
                {
                    return View(categoria);
                }

                ViewBag.Mensaje = "No existe la categoría.";
                return View(new Categoria());
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Categoria());
            }
        }

        [HttpPost]
        public ActionResult FormCategoriasModificar(Categoria categoria)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                if (categoria == null)
                {
                    throw new Exception("No se recibieron los datos de la categoría.");
                }


                categoria.Validar();
                FabricaLogica.GetLCategoria().ModificarCategoria(categoria, usuL);
                return RedirectToAction("FormCategoriaListar", "Categoria");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(categoria ?? new Categoria());
            }
        }

        [HttpGet]
        public ActionResult FormCategoriaConsultar(string CatCod)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Categoria categoria = FabricaLogica.GetLCategoria().BuscarCategoria(CatCod, usuL);

                if (categoria != null)
                {
                    return View(categoria);
                }

                ViewBag.Mensaje = "No existe la categoría con el código proporcionado.";
                return View(new Categoria());
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Categoria());
            }
        }

        [HttpGet]
        public ActionResult FormCategoriaEliminar(string CatCod)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Categoria categoria = FabricaLogica.GetLCategoria().BuscarCategoria(CatCod, usuL);

                if (categoria != null)
                {
                    return View(categoria);
                }

                ViewBag.Mensaje = "Categoría no encontrada.";
                return View(new Categoria());
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Categoria());
            }
        }

        [HttpPost]
        public ActionResult FormCategoriaEliminar(Categoria C)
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
                    throw new Exception("No se recibieron los datos de la categoría.");
                }

                FabricaLogica.GetLCategoria().EliminarCategoria(C, usuL);
                return RedirectToAction("FormCategoriaListar", "Categoria");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(C ?? new Categoria());
            }
        }
    }
}
