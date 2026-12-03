using System.Data;
using CEntidades;
using CReglas;
using Microsoft.AspNetCore.Mvc;

namespace NexusGamblerWeb.Controllers;

public class JugadorController : Controller
{
    private readonly CRegJugador _reglas;
    public JugadorController(CRegJugador reglas) => _reglas = reglas;

    [HttpGet]
    public IActionResult Index() => View(new CEJugador());

    [HttpPost]
    public IActionResult Guardar(CEJugador jugador)
    {
        try
        {
            ViewBag.Mensaje = _reglas.Guardar_jugador(jugador) ? "Jugador guardado" : "Error al guardar el jugador";
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", jugador);
    }

    [HttpPost]
    public IActionResult Consultar(CEJugador jugador)
    {
        try
        {
            var ds = _reglas.Consultar_jugador(jugador);
            if (ds.Tables[0].Rows.Count == 0)
            {
                ViewBag.Mensaje = "Jugador no existe";
            }
            else
            {
                DataRow r = ds.Tables[0].Rows[0];
                jugador.Tip_doc = r["tip_doc"].ToString()!;
                jugador.Nom_jugador = r["nom_jugador"].ToString()!;
                jugador.Correo = r["correo"].ToString()!;
                jugador.Telefono = r["telefono"].ToString()!;
                jugador.Saldo = Convert.ToDecimal(r["saldo"]);
                jugador.Activo = Convert.ToBoolean(r["activo"]);
                ModelState.Clear();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", jugador);
    }

    [HttpPost]
    public IActionResult Anular(CEJugador jugador)
    {
        try
        {
            ViewBag.Mensaje = _reglas.Anular_jugador(jugador) ? "Jugador desactivado" : "No se pudo desactivar";
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = ex.Message;
        }
        return View("Index", jugador);
    }
}
