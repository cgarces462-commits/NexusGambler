using System.Data;
using CEntidades;
using CReglas;
using Microsoft.AspNetCore.Mvc;

namespace NexusGamblerWeb.Controllers;

public class JuegoController : Controller
{
    private readonly CRegJuego _reglas;
    public JuegoController(CRegJuego reglas) => _reglas = reglas;

    [HttpGet]
    public IActionResult Index() => View(new CEJuego());

    [HttpPost]
    public IActionResult Guardar(CEJuego juego)
    {
        try
        {
            ViewBag.Mensaje = _reglas.Guardar_juego(juego) ? "Juego guardado" : "Error al guardar el juego";
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", juego);
    }

    [HttpPost]
    public IActionResult Consultar(CEJuego juego)
    {
        try
        {
            var ds = _reglas.Consultar_juego(juego);
            if (ds.Tables[0].Rows.Count == 0)
            {
                ViewBag.Mensaje = "Juego no existe";
            }
            else
            {
                DataRow r = ds.Tables[0].Rows[0];
                juego.Nom_juego = r["nom_juego"].ToString()!;
                juego.Categoria = r["categoria"].ToString()!;
                juego.Apuesta_min = Convert.ToDecimal(r["apuesta_min"]);
                juego.Apuesta_max = Convert.ToDecimal(r["apuesta_max"]);
                juego.Activo = Convert.ToBoolean(r["activo"]);
                ModelState.Clear();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", juego);
    }

    [HttpPost]
    public IActionResult Anular(CEJuego juego)
    {
        try
        {
            ViewBag.Mensaje = _reglas.Anular_juego(juego) ? "Juego desactivado" : "No se pudo desactivar";
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", juego);
    }
}
