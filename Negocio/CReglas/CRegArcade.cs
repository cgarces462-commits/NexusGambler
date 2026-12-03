using System.Data;
using CEntidades;

namespace CReglas;

public sealed record ResultadoJugadaArcade(
    bool Ok,
    string Mensaje,
    decimal NuevoSaldo,
    decimal Premio,
    string CodApuesta,
    List<HistorialJugadaDto> Historial
);

public sealed record HistorialJugadaDto(
    string Codigo,
    string Fecha,
    string Monto,
    string Resultado,
    string Premio
);

/// <summary>
/// Reglas de negocio compartidas para los juegos arcade conectados a la base de datos.
/// </summary>
public class CRegArcade
{
    private readonly CRegJugador _regJugador;
    private readonly CRegJuego _regJuego;
    private readonly CRegApuesta _regApuesta;

    public CRegArcade(CRegJugador regJugador, CRegJuego regJuego, CRegApuesta regApuesta)
    {
        _regJugador = regJugador;
        _regJuego = regJuego;
        _regApuesta = regApuesta;
    }

    public (decimal min, decimal max) ObtenerLimitesJuego(
        string idJuego, string nomJuego, string categoria, decimal defaultMin, decimal defaultMax)
    {
        try
        {
            var ds = _regJuego.Consultar_juego(new CEJuego { Id_juego = idJuego });
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                return (Convert.ToDecimal(r["apuesta_min"]), Convert.ToDecimal(r["apuesta_max"]));
            }

            // Auto-registrar el juego en BD si aún no existe para evitar error de FK en apuesta
            _regJuego.Guardar_juego(new CEJuego
            {
                Id_juego = idJuego,
                Nom_juego = nomJuego,
                Categoria = categoria,
                Apuesta_min = defaultMin,
                Apuesta_max = defaultMax,
                Activo = true
            });
        }
        catch
        {
            // Fallback seguro si no hay conexión momentánea
        }

        return (defaultMin, defaultMax);
    }

    public CEJugador? ObtenerJugador(string idJugador)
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

    public List<HistorialJugadaDto> ObtenerHistorial(string idJugador, string nomJuego)
    {
        var lista = new List<HistorialJugadaDto>();
        try
        {
            var ds = _regApuesta.Consultar_apuestas_jugador(new CEApuesta { Id_jugador = idJugador });
            if (ds.Tables.Count == 0) return lista;

            foreach (DataRow r in ds.Tables[0].Rows)
            {
                if (!string.Equals(r["nom_juego"].ToString(), nomJuego, StringComparison.OrdinalIgnoreCase))
                    continue;

                lista.Add(new HistorialJugadaDto(
                    r["cod_apuesta"].ToString() ?? "",
                    Convert.ToDateTime(r["fecha"]).ToString("dd/MM/yyyy"),
                    Convert.ToDecimal(r["monto_apostado"]).ToString("N2"),
                    r["resultado"].ToString() ?? "",
                    Convert.ToDecimal(r["premio"]).ToString("N2")
                ));
            }
            lista.Reverse();
        }
        catch
        {
            // Ignorar si no hay historial aún
        }

        return lista.Take(8).ToList();
    }

    public ResultadoJugadaArcade RegistrarJugada(
        string idJugador,
        string idJuego,
        string nomJuego,
        string categoria,
        string prefijoCod,
        decimal montoApostado,
        decimal premio,
        string resultado,
        decimal defaultMin,
        decimal defaultMax)
    {
        var jugador = ObtenerJugador(idJugador);
        if (jugador == null || !jugador.Activo)
        {
            return new ResultadoJugadaArcade(false, "Jugador no encontrado o inactivo.", 0, 0, "", new());
        }

        var (apuestaMin, apuestaMax) = ObtenerLimitesJuego(idJuego, nomJuego, categoria, defaultMin, defaultMax);
        if (montoApostado < apuestaMin || montoApostado > apuestaMax)
        {
            return new ResultadoJugadaArcade(false, $"La apuesta debe estar entre ${apuestaMin:N2} y ${apuestaMax:N2}.", jugador.Saldo, 0, "", new());
        }

        if (montoApostado > jugador.Saldo)
        {
            return new ResultadoJugadaArcade(false, "Saldo insuficiente para esa apuesta.", jugador.Saldo, 0, "", new());
        }

        if (premio < 0) premio = 0;

        decimal nuevoSaldo = jugador.Saldo - montoApostado + premio;
        jugador.Saldo = nuevoSaldo;
        _regJugador.Guardar_jugador(jugador);

        string codApuesta = prefijoCod + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        if (resultado.Length > 20) resultado = resultado[..20];

        var apuesta = new CEApuesta
        {
            Cod_apuesta = codApuesta,
            Fecha = DateTime.Today,
            Hora = DateTime.Now.TimeOfDay,
            Id_jugador = jugador.Id_jugador,
            Id_juego = idJuego,
            Monto_apostado = montoApostado,
            Resultado = resultado,
            Premio = premio,
            Activo = true
        };

        _regApuesta.Guardar_apuesta(apuesta);
        var historial = ObtenerHistorial(idJugador, nomJuego);

        return new ResultadoJugadaArcade(true, "Jugada registrada", nuevoSaldo, premio, codApuesta, historial);
    }
}
