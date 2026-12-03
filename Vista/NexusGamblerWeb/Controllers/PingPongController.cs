using System.Data;
using CEntidades;
using CReglas;
using Microsoft.AspNetCore.Mvc;

namespace NexusGamblerWeb.Controllers;

public class PingPongController : Controller
{
    private const string IdJuegoPingPong = "PINGPONG";
    private readonly CRegJugador _regJugador;
    private readonly CRegJuego _regJuego;
    private readonly CRegApuesta _regApuesta;

    public PingPongController(CRegJugador regJugador, CRegJuego regJuego, CRegApuesta regApuesta)
    {
        _regJugador = regJugador;
        _regJuego = regJuego;
        _regApuesta = regApuesta;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var (apuestaMin, apuestaMax) = ObtenerLimitesJuego();
        ViewBag.ApuestaMin = apuestaMin;
        ViewBag.ApuestaMax = apuestaMax;

        string? jugadorId = HttpContext.Session.GetString("JugadorId");
        ViewBag.EstaLogueado = !string.IsNullOrEmpty(jugadorId);

        if (!string.IsNullOrEmpty(jugadorId))
        {
            var jugador = ObtenerJugador(jugadorId);
            if (jugador != null)
            {
                ViewBag.JugadorNombre = jugador.Nom_jugador;
                ViewBag.JugadorSaldo = jugador.Saldo;
                HttpContext.Session.SetString("JugadorSaldo", jugador.Saldo.ToString("N2"));
            }

            ViewBag.Historial = ObtenerHistorial(jugadorId);
        }

        return View();
    }

    [HttpPost]
    public IActionResult RegistrarPartida([FromBody] PartidaRequest req)
    {
        string? jugadorId = HttpContext.Session.GetString("JugadorId");
        if (string.IsNullOrEmpty(jugadorId))
        {
            return Unauthorized(new { ok = false, mensaje = "Debes iniciar sesión para apostar y guardar tu puntaje." });
        }

        var jugador = ObtenerJugador(jugadorId);
        if (jugador == null || !jugador.Activo)
        {
            return BadRequest(new { ok = false, mensaje = "Jugador no encontrado o inactivo." });
        }

        var (apuestaMin, apuestaMax) = ObtenerLimitesJuego();
        if (req.MontoApostado < apuestaMin || req.MontoApostado > apuestaMax)
        {
            return BadRequest(new { ok = false, mensaje = $"La apuesta debe estar entre ${apuestaMin:N2} y ${apuestaMax:N2}." });
        }

        if (req.MontoApostado > jugador.Saldo)
        {
            return BadRequest(new { ok = false, mensaje = "Saldo insuficiente para esa apuesta." });
        }

        bool ganado = req.PuntosJugador > req.PuntosCpu;
        decimal premio = ganado ? req.MontoApostado * 2m : 0m;
        decimal nuevoSaldo = jugador.Saldo - req.MontoApostado + premio;

        jugador.Saldo = nuevoSaldo;
        _regJugador.Guardar_jugador(jugador);

        string codApuesta = "PP" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        string resultado = ganado
            ? $"Ganó {req.PuntosJugador}-{req.PuntosCpu}"
            : $"Perdió {req.PuntosJugador}-{req.PuntosCpu}";

        if (resultado.Length > 20) resultado = resultado[..20];

        var apuesta = new CEApuesta
        {
            Cod_apuesta = codApuesta,
            Fecha = DateTime.Today,
            Hora = DateTime.Now.TimeOfDay,
            Id_jugador = jugador.Id_jugador,
            Id_juego = IdJuegoPingPong,
            Monto_apostado = req.MontoApostado,
            Resultado = resultado,
            Premio = premio,
            Activo = true
        };

        _regApuesta.Guardar_apuesta(apuesta);
        HttpContext.Session.SetString("JugadorSaldo", nuevoSaldo.ToString("N2"));

        return Json(new
        {
            ok = true,
            ganado,
            resultado,
            premio,
            nuevoSaldo,
            nuevoSaldoTexto = nuevoSaldo.ToString("N2"),
            codApuesta,
            historial = ObtenerHistorial(jugadorId)
        });
    }

    private (decimal min, decimal max) ObtenerLimitesJuego()
    {
        try
        {
            var ds = _regJuego.Consultar_juego(new CEJuego { Id_juego = IdJuegoPingPong });
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                return (Convert.ToDecimal(r["apuesta_min"]), Convert.ToDecimal(r["apuesta_max"]));
            }
        }
        catch
        {
            // Fallback si aún no está creado en BD
        }
        return (10m, 5000m);
    }

    private CEJugador? ObtenerJugador(string idJugador)
    {
        var ds = _regJugador.Consultar_jugador(new CEJugador { Id_jugador = idJugador });
        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return null;

        DataRow r = ds.Tables[0].Rows[0];
        return new CEJugador
        {
            Id_jugador = r["id_jugador"].ToString()!,
            Tip_doc = r["tip_doc"].ToString()!,
            Nom_jugador = r["nom_jugador"].ToString()!,
            Correo = r["correo"].ToString()!,
            Telefono = r["telefono"].ToString()!,
            Saldo = Convert.ToDecimal(r["saldo"]),
            Activo = Convert.ToBoolean(r["activo"])
        };
    }

    private List<object> ObtenerHistorial(string idJugador)
    {
        var lista = new List<object>();
        try
        {
            var ds = _regApuesta.Consultar_apuestas_jugador(new CEApuesta { Id_jugador = idJugador });
            if (ds.Tables.Count == 0) return lista;

            foreach (DataRow r in ds.Tables[0].Rows)
            {
                if (!string.Equals(r["nom_juego"].ToString(), "Ping Pong Space", StringComparison.OrdinalIgnoreCase))
                    continue;

                lista.Add(new
                {
                    codigo = r["cod_apuesta"].ToString(),
                    fecha = Convert.ToDateTime(r["fecha"]).ToString("dd/MM/yyyy"),
                    monto = Convert.ToDecimal(r["monto_apostado"]).ToString("N2"),
                    resultado = r["resultado"].ToString(),
                    premio = Convert.ToDecimal(r["premio"]).ToString("N2")
                });
            }
            lista.Reverse();
        }
        catch
        {
            // Ignorar si no hay historial aún
        }
        return lista.Take(8).ToList();
    }

    public class PartidaRequest
    {
        public decimal MontoApostado { get; set; }
        public int PuntosJugador { get; set; }
        public int PuntosCpu { get; set; }
    }
}
