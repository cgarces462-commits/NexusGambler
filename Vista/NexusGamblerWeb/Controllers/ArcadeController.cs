using CReglas;
using Microsoft.AspNetCore.Mvc;

namespace NexusGamblerWeb.Controllers;

public class ArcadeController : Controller
{
    private readonly CRegArcade _arcade;

    private static readonly Dictionary<string, (string Nombre, string Categoria, string Prefijo, decimal Min, decimal Max)> JuegosDb =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["RULETA"]    = ("Ruleta Cyber Neon", "Ruleta", "RL", 10m, 5000m),
            ["RASCA"]     = ("Rasca y Gana Glitch", "Instantaneo", "RG", 5m, 2000m),
            ["MAQUINITA"] = ("Pin-Pin-Pum Slots", "Tragamonedas", "MQ", 10m, 3000m),
            ["DADOS"]     = ("Dados Cuanticos", "Dados", "DD", 10m, 4000m),
            ["PLINKO"]    = ("Plinko Matrix", "Arcade", "PK", 5m, 2500m),
            ["AVESTRUZ"]  = ("Carrera de Avestruces", "Carreras", "AV", 20m, 5000m)
        };

    public ArcadeController(CRegArcade arcade) => _arcade = arcade;

    [HttpGet] public IActionResult Ruleta()    => CargarVistaJuego("RULETA");
    [HttpGet] public IActionResult Rasca()     => CargarVistaJuego("RASCA");
    [HttpGet] public IActionResult Maquinita() => CargarVistaJuego("MAQUINITA");
    [HttpGet] public IActionResult Dados()     => CargarVistaJuego("DADOS");
    [HttpGet] public IActionResult Plinko()    => CargarVistaJuego("PLINKO");
    [HttpGet] public IActionResult Avestruz()  => CargarVistaJuego("AVESTRUZ");

    /// <summary>
    /// Juego de muestra sin conexión a base de datos (El Cruce de la Gallina).
    /// </summary>
    [HttpGet]
    public IActionResult Gallina()
    {
        ViewBag.EsDemo = true;
        ViewBag.EstaLogueado = !string.IsNullOrEmpty(HttpContext.Session.GetString("JugadorId"));
        return View();
    }

    [HttpPost]
    public IActionResult RegistrarJugada([FromBody] JugadaArcadeRequest req)
    {
        if (!JuegosDb.TryGetValue(req.JuegoId, out var meta))
        {
            return BadRequest(new { ok = false, mensaje = "Juego no registrado en base de datos." });
        }

        string? jugadorId = HttpContext.Session.GetString("JugadorId");
        if (string.IsNullOrEmpty(jugadorId))
        {
            return Unauthorized(new { ok = false, mensaje = "Debes iniciar sesión para apostar y guardar tu jugada en BD." });
        }

        var res = _arcade.RegistrarJugada(
            jugadorId,
            req.JuegoId.ToUpperInvariant(),
            meta.Nombre,
            meta.Categoria,
            meta.Prefijo,
            req.MontoApostado,
            req.Premio,
            req.Resultado ?? "Jugada",
            meta.Min,
            meta.Max);

        if (!res.Ok)
        {
            return BadRequest(new { ok = false, mensaje = res.Mensaje });
        }

        HttpContext.Session.SetString("JugadorSaldo", res.NuevoSaldo.ToString("N2"));

        return Json(new
        {
            ok = true,
            ganado = res.Premio > 0,
            premio = res.Premio,
            nuevoSaldo = res.NuevoSaldo,
            nuevoSaldoTexto = res.NuevoSaldo.ToString("N2"),
            codApuesta = res.CodApuesta,
            historial = res.Historial.Select(h => new
            {
                codigo = h.Codigo,
                fecha = h.Fecha,
                monto = h.Monto,
                resultado = h.Resultado,
                premio = h.Premio
            })
        });
    }

    private IActionResult CargarVistaJuego(string idJuego)
    {
        var meta = JuegosDb[idJuego];
        var (min, max) = _arcade.ObtenerLimitesJuego(idJuego, meta.Nombre, meta.Categoria, meta.Min, meta.Max);
        ViewBag.JuegoId = idJuego;
        ViewBag.JuegoNombre = meta.Nombre;
        ViewBag.ApuestaMin = min;
        ViewBag.ApuestaMax = max;

        string? jugadorId = HttpContext.Session.GetString("JugadorId");
        ViewBag.EstaLogueado = !string.IsNullOrEmpty(jugadorId);

        if (!string.IsNullOrEmpty(jugadorId))
        {
            var jugador = _arcade.ObtenerJugador(jugadorId);
            if (jugador != null)
            {
                ViewBag.JugadorNombre = jugador.Nom_jugador;
                ViewBag.JugadorSaldo = jugador.Saldo;
                HttpContext.Session.SetString("JugadorSaldo", jugador.Saldo.ToString("N2"));
            }

            ViewBag.Historial = _arcade.ObtenerHistorial(jugadorId, meta.Nombre);
        }

        return View();
    }

    public class JugadaArcadeRequest
    {
        public string JuegoId { get; set; } = "";
        public decimal MontoApostado { get; set; }
        public decimal Premio { get; set; }
        public string? Resultado { get; set; }
    }
}
