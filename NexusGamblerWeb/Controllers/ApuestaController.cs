using System.Data;
using CEntidades;
using CReglas;
using Microsoft.AspNetCore.Mvc;

namespace NexusGamblerWeb.Controllers;

public class ApuestaController : Controller
{
    private readonly CRegApuesta _reglas;
    public ApuestaController(CRegApuesta reglas) => _reglas = reglas;

    [HttpGet]
    public IActionResult Index() => View(new CEApuesta());

    [HttpPost]
    public IActionResult Guardar(CEApuesta apuesta)
    {
        try
        {
            ViewBag.Mensaje = _reglas.Guardar_apuesta(apuesta) ? "Apuesta guardada" : "Error al guardar la apuesta";
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", apuesta);
    }

    [HttpPost]
    public IActionResult Consultar(CEApuesta apuesta)
    {
        try
        {
            var ds = _reglas.Consultar_apuesta(apuesta);
            if (ds.Tables[0].Rows.Count == 0)
            {
                ViewBag.Mensaje = "Apuesta no existe";
            }
            else
            {
                DataRow r = ds.Tables[0].Rows[0];
                apuesta.Fecha = Convert.ToDateTime(r["fecha"]);
                apuesta.Hora = (TimeSpan)r["hora"];
                apuesta.Id_jugador = r["id_jugador"].ToString()!;
                apuesta.Id_juego = r["id_juego"].ToString()!;
                apuesta.Monto_apostado = Convert.ToDecimal(r["monto_apostado"]);
                apuesta.Resultado = r["resultado"].ToString()!;
                apuesta.Premio = Convert.ToDecimal(r["premio"]);
                apuesta.Activo = Convert.ToBoolean(r["activo"]);
                ModelState.Clear();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", apuesta);
    }

    [HttpPost]
    public IActionResult Anular(CEApuesta apuesta)
    {
        try
        {
            ViewBag.Mensaje = _reglas.Anular_apuesta(apuesta) ? "Apuesta anulada" : "No se pudo anular";
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", apuesta);
    }
}
