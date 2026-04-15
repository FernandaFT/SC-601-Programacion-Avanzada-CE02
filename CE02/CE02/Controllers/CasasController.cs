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
            return View();
        }
        #endregion
    }
}