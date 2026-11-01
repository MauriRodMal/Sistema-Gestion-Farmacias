using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using EC;
using Logica;

namespace SitioMVC.Controllers
{
    public class ArticuloController : Controller
    {
        private List<string> ObtenerTiposPresentacion()
        {
            List<string> listaTipoPresentacion = new List<string>();

            listaTipoPresentacion.Add("Seleccione Tipo");
            listaTipoPresentacion.Add("Blíster");
            listaTipoPresentacion.Add("Frasco");
            listaTipoPresentacion.Add("Sobre");
            listaTipoPresentacion.Add("Unidad");

            return listaTipoPresentacion;
        }

        private void CargarListasFormulario(Empleado usuL, string categoriaSeleccionada = null, string presentacionSeleccionada = null)
        {
            List<Categoria> listCategoria = FabricaLogica.GetLCategoria().Listar(usuL);

            ViewBag.ListaCategoria = new SelectList(listCategoria, "CatCod", "CatNom", categoriaSeleccionada);

            ViewBag.ListaPresentacion = new SelectList(ObtenerTiposPresentacion(), presentacionSeleccionada);
        }

        private void CargarListasFormularioSeguro(Empleado usuL, string categoriaSeleccionada = null, string presentacionSeleccionada = null)
        {
            try
            {
                CargarListasFormulario(usuL, categoriaSeleccionada, presentacionSeleccionada);
            }
            catch (Exception)
            {
                ViewBag.ListaCategoria = new SelectList(new List<Categoria>(), "CatCod", "CatNom");

                ViewBag.ListaPresentacion = new SelectList(ObtenerTiposPresentacion(), presentacionSeleccionada);
            }
        }
        private void ValidarErroresConversion()
        {
            if (ModelState.ContainsKey("ArtPre") && ModelState["ArtPre"].Errors.Count > 0)
            {
                throw new Exception("El precio debe ser un número válido.");
            }

            if (ModelState.ContainsKey("ArtTam") && ModelState["ArtTam"].Errors.Count > 0)
            {
                throw new Exception("El tamaño debe ser un número entero válido.");
            }

            if (ModelState.ContainsKey("ArtFechVen") && ModelState["ArtFechVen"].Errors.Count > 0)
            {
                throw new Exception("Debe ingresar una fecha de vencimiento válida.");
            }
        }

        public ActionResult FormArticulosListar(string nombre)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Empleado usuDB = FabricaLogica.GetLEmpleado().BuscarEmpleado(usuL.EmpUsu, usuL);

                if (usuDB == null)
                {
                    Session["EmpLogueado"] = null;
                    return RedirectToAction("Ingresar", "Empleado");
                }

                List<Articulo> _lista = FabricaLogica.GetLArticulo().Listar(usuL);

                if (_lista == null || _lista.Count == 0)
                {
                    throw new Exception("No hay Articulos");
                }

                if (string.IsNullOrEmpty(nombre))
                {
                    return View(_lista);
                }
                else
                {
                    _lista = (from unA in _lista
                              where unA.ArtNom.Trim().ToLower().StartsWith(nombre.Trim().ToLower())
                              select unA).ToList();

                    return View(_lista);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Articulo>());
            }
        }

        [HttpGet]
        public ActionResult FormModificarArticulo(string ArtCod)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                List<Categoria> listCategoria = FabricaLogica.GetLCategoria().Listar(usuL);

                Session["ListCategoria"] = listCategoria;

                Articulo articulo = FabricaLogica.GetLArticulo().BuscarArticulo(ArtCod, usuL);

                if (articulo == null)
                {
                    throw new Exception("No existe articulo");
                }

                CargarListasFormulario(
                    usuL,
                    articulo.ArtCatCod != null
                        ? articulo.ArtCatCod.CatCod
                        : null,
                    articulo.ArtTipo);

                return View(articulo);
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;

                Empleado usuL = (Empleado)Session["EmpLogueado"];

                CargarListasFormularioSeguro(usuL);

                return View(new Articulo());
            }
        }

        [HttpPost]
        public ActionResult FormModificarArticulo(Articulo articulo, string seleccionCategoria, string SeleccionPresentacion)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ValidarErroresConversion();

                Categoria categoria = FabricaLogica.GetLCategoria().BuscarCategoria(seleccionCategoria, usuL);

                articulo.ArtCatCod = categoria;
                articulo.ArtTipo = SeleccionPresentacion;

                articulo.Validar();

                FabricaLogica.GetLArticulo().ModificarArticulo(articulo, usuL);

                return RedirectToAction("FormArticulosListar", "Articulo");
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;

                Empleado usuL = (Empleado)Session["EmpLogueado"];

                CargarListasFormularioSeguro(
                    usuL,
                    articulo != null && articulo.ArtCatCod != null
                        ? articulo.ArtCatCod.CatCod
                        : null,
                    articulo != null ? articulo.ArtTipo : null);

                return View(articulo ?? new Articulo());
            }
        }

        [HttpGet]
        public ActionResult FormEliminarArticulo(string ArtCod)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Articulo articulo = FabricaLogica.GetLArticulo().BuscarArticulo(ArtCod, usuL);

                if (articulo != null)
                {
                    return View(articulo);
                }
                else
                {
                    throw new Exception("No existe articulo");
                }
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;
                return View(new Articulo());
            }
        }

        [HttpPost]
        public ActionResult FormEliminarArticulo(Articulo articulo)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                if (articulo == null)
                {
                    throw new Exception("No se recibió el artículo a eliminar");
                }

                FabricaLogica.GetLArticulo().EliminarArticulo(articulo, usuL);

                return RedirectToAction("FormArticulosListar", "Articulo");
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;
                return View(articulo ?? new Articulo());
            }
        }

        [HttpGet]
        public ActionResult FormAgregarArticulo()
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                CargarListasFormulario(usuL);

                return View();
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;

                Empleado usuL = (Empleado)Session["EmpLogueado"];

                CargarListasFormularioSeguro(usuL);

                return View();
            }
        }

        [HttpPost]
        public ActionResult FormAgregarArticulo(Articulo articulo, string seleccionCategoria, string SeleccionPresentacion)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                if (articulo == null)
                {
                    throw new Exception("No se recibieron los datos del artículo");
                }

                ValidarErroresConversion();

                Categoria categoria = FabricaLogica.GetLCategoria().BuscarCategoria(seleccionCategoria, usuL);

                articulo.ArtCatCod = categoria;
                articulo.ArtTipo = SeleccionPresentacion;

                articulo.Validar();

                FabricaLogica.GetLArticulo().AgregarArticulo(articulo, usuL);

                return RedirectToAction("FormArticulosListar", "Articulo");
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;

                Empleado usuL = (Empleado)Session["EmpLogueado"];

                CargarListasFormularioSeguro(usuL, seleccionCategoria, SeleccionPresentacion);
                return View(articulo ?? new Articulo());
            }
        }

        [HttpGet]
        public ActionResult FormConsultarArticulo(string ArtCod)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Articulo unArticulo = FabricaLogica.GetLArticulo().BuscarArticulo(ArtCod, usuL);

                if (unArticulo != null)
                {
                    return View(unArticulo);
                }
                else
                {
                    throw new Exception("No existe articulo");
                }
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;
                return View(new Articulo());
            }
        }

        public ActionResult ListadoInteractivoArticulos(string nombre, string ArticuloCat)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                List<Articulo> listArt = FabricaLogica.GetLArticulo().Listar(usuL);

                if (listArt == null || listArt.Count == 0)
                {
                    throw new Exception("No hay articulos para mostrar");
                }

                listArt = (from unA in listArt
                           orderby unA.ArtNom
                           select unA).ToList();

                List<Categoria> listCat = FabricaLogica.GetLCategoria().Listar(usuL);
                listCat.Insert(0, new Categoria("0", "Seleccione una Cat"));

                ViewBag.ListaAC = new SelectList(listCat, "CatCod", "CatNom", ArticuloCat);

                if (!String.IsNullOrEmpty(nombre))
                {
                    listArt = (from unA in listArt
                               where unA.ArtNom.ToLower().StartsWith(nombre.Trim().ToLower())
                               select unA).ToList();
                }

                if (!String.IsNullOrEmpty(ArticuloCat) && ArticuloCat.Trim() != "0")
                {
                    listArt = (from unA in listArt
                               where unA.ArtCatCod != null && unA.ArtCatCod.CatCod == ArticuloCat
                               select unA).ToList();
                }

                return View(listArt);
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;

                ViewBag.ListaAC = new SelectList(new List<Categoria>
                    {
                        new Categoria("0", "Seleccione una Cat")
                    },"CatCod", "CatNom");

                return View(new List<Articulo>());
            }
        }

        public ActionResult DatosCompletos(string ArtCod)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Articulo unArticulo = FabricaLogica.GetLArticulo().BuscarArticulo(ArtCod, usuL);

                if (unArticulo != null)
                {
                    return View(unArticulo);
                }
                else
                {
                    throw new Exception("No existe el articulo");
                }
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;
                return View(new Articulo());
            }
        }

        public ActionResult ArticulosCli(string CliCi)
        {
            try
            {
                Empleado usuL = (Empleado)Session["EmpLogueado"];

                if (usuL == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                Cliente cli = FabricaLogica.GetLCliente().BuscarCliente(CliCi, usuL);

                if (cli == null)
                {
                    throw new Exception("No existe el cliente");
                }

                List<Venta> listaVen = FabricaLogica.GetLVenta().Listar(usuL);

                if (listaVen == null)
                {
                    throw new Exception("No hay ventas para consultar");
                }

                List<Articulo> listArt =
                    (from unV in listaVen
                     where unV.VenCliCi != null && unV.VenCliCi.CliCi == cli.CliCi
                     from unA in unV.ListaDetVen
                     where unA != null && unA.DetVenArtCod != null
                     orderby unA.DetVenArtCod.ArtNom
                     group unA.DetVenArtCod by unA.DetVenArtCod.ArtCod
                     into grupo
                     select grupo.First()).ToList();

                if (listArt.Count == 0)
                {
                    throw new Exception("No hay articulos para listar");
                }
                else
                {
                    return View(listArt);
                }
            }
            catch (Exception ex)
            {
                if (Session["EmpLogueado"] == null)
                {
                    return RedirectToAction("Ingresar", "Empleado");
                }

                ViewBag.Mensaje = ex.Message;
                return View(new List<Articulo>());
            }
        }
    }
}
