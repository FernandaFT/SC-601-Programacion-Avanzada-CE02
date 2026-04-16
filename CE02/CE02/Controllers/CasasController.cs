using CE02.EntityFramework;
using CE02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CE02.Controllers
{
    public class CasasController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }


    #region Consultar
    [HttpGet]
        public ActionResult Consultar()
        {
            using (var context = new CasoEstudioKNEntities())
            {
                var lista = context.ConsultarCasas()
                    .Select(x => new CasasModel
                    {
                        IdCasa = x.IdCasa,
                        DescripcionCasa = x.DescripcionCasa,
                        PrecioCasa = x.PrecioCasa,
                        UsuarioAlquiler = x.UsuarioAlquiler,
                        Estado = x.Estado,
                        FechaAlquiler = x.FechaAlquiler
                    }).ToList();

                return View(lista);
            }
        }
        #endregion

        #region Alquiler

        [HttpGet]
        public ActionResult Alquiler()
        {
            using (var context = new CasoEstudioKNEntities())
            {
                var lista = context.CasasSistema
                    .Where(x => x.UsuarioAlquiler == null || x.UsuarioAlquiler == "")
                    .Select(x => new
                    {
                        Value = x.IdCasa,
                        Text = x.DescripcionCasa,
                        Precio = x.PrecioCasa
                    }).ToList();

                ViewBag.ListaCasas = lista;

                return View();
            }
        }

        [HttpPost]
        public ActionResult Alquiler(CasasModel model)
        {
            if (string.IsNullOrEmpty(model.UsuarioAlquiler))
            {
                CargarCasas();
                return View(model);
            }

            using (var context = new CasoEstudioKNEntities())
            {
                var casa = context.CasasSistema.Find(model.IdCasa);

                if (casa != null && (casa.UsuarioAlquiler == null || casa.UsuarioAlquiler == ""))
                {
                    casa.UsuarioAlquiler = model.UsuarioAlquiler;
                    casa.FechaAlquiler = DateTime.Now;

                    context.SaveChanges();
                }

                return RedirectToAction("Consultar");
            }
        }

        private void CargarCasas()
        {
            using (var context = new CasoEstudioKNEntities())
            {
                var lista = context.CasasSistema
                    .Where(x => x.UsuarioAlquiler == null || x.UsuarioAlquiler == "")
                    .Select(x => new
                    {
                        Value = x.IdCasa,
                        Text = x.DescripcionCasa,
                        Precio = x.PrecioCasa
                    }).ToList();

                ViewBag.ListaCasas = lista;
            }
        }

        #endregion
    }


}
