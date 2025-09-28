using System.Web.Mvc;
using System.Linq;
using System.Collections.Generic;
using CapaDatos;
using CapaModelo;
using static CapaDatos.CD_Reportes;

namespace VentasWeb.Controllers
{
    public class GraficosController : Controller
    {
        public ActionResult Index()
        {
            CD_Reportes cd = CD_Reportes.Instancia;
            List<ReporteProductoMasVendido> lista = cd.ObtenerProductosMasVendidos();

            var datos = lista.Select(p => new {
                nombre = p.NombreProducto,
                cantidad = p.CantidadVendida
            }).ToList();

            ViewBag.DatosGrafico = datos;

            return View();
        }
    }
}
