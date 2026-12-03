using System.Data;
using CEntidades;
using CReglas;
using Microsoft.AspNetCore.Mvc;

namespace NexusGamblerWeb.Controllers;

public class CuentaController : Controller
{
    private readonly CRegJugador _reglas;
    public CuentaController(CRegJugador reglas) => _reglas = reglas;

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string idJugador, string correo)
    {
        if (string.IsNullOrWhiteSpace(idJugador) || string.IsNullOrWhiteSpace(correo))
        {
            ViewBag.Error = "Ingresa tu ID de jugador y correo electrónico.";
            return View();
        }

        try
        {
            var ds = _reglas.Consultar_jugador(new CEJugador { Id_jugador = idJugador.Trim() });
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                ViewBag.Error = "No existe un jugador con ese ID.";
                return View();
            }

            DataRow row = ds.Tables[0].Rows[0];
            bool activo = Convert.ToBoolean(row["activo"]);
            string correoDb = row["correo"].ToString() ?? "";

            if (!activo)
            {
                ViewBag.Error = "Esta cuenta de jugador está desactivada.";
                return View();
            }

            if (!string.Equals(correoDb.Trim(), correo.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Error = "El correo no coincide con el ID de jugador.";
                return View();
            }

            HttpContext.Session.SetString("JugadorId", row["id_jugador"].ToString()!);
            HttpContext.Session.SetString("JugadorNombre", row["nom_jugador"].ToString()!);
            HttpContext.Session.SetString("JugadorSaldo", Convert.ToDecimal(row["saldo"]).ToString("N2"));

            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"Error al iniciar sesión: {ex.Message}";
            return View();
        }
    }

    [HttpGet]
    public IActionResult Registro() => View(new CEJugador { Saldo = 1000 });

    [HttpPost]
    public IActionResult Registro(CEJugador jugador)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(jugador.Id_jugador) ||
                string.IsNullOrWhiteSpace(jugador.Nom_jugador) ||
                string.IsNullOrWhiteSpace(jugador.Correo) ||
                string.IsNullOrWhiteSpace(jugador.Telefono))
            {
                ViewBag.Error = "Completa todos los campos obligatorios.";
                return View(jugador);
            }

            var existente = _reglas.Consultar_jugador(new CEJugador { Id_jugador = jugador.Id_jugador.Trim() });
            if (existente.Tables.Count > 0 && existente.Tables[0].Rows.Count > 0)
            {
                ViewBag.Error = "Ya existe un jugador registrado con ese ID.";
                return View(jugador);
            }

            jugador.Id_jugador = jugador.Id_jugador.Trim();
            jugador.Correo = jugador.Correo.Trim();
            jugador.Activo = true;

            _reglas.Guardar_jugador(jugador);

            HttpContext.Session.SetString("JugadorId", jugador.Id_jugador);
            HttpContext.Session.SetString("JugadorNombre", jugador.Nom_jugador);
            HttpContext.Session.SetString("JugadorSaldo", jugador.Saldo.ToString("N2"));

            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(jugador);
        }
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
