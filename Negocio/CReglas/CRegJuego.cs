using System.Data;
using CDatos;
using CEntidades;

namespace CReglas;

public class CRegJuego
{
    private readonly CDJuego _datos;
    public CRegJuego(CDJuego datos) => _datos = datos;

    public bool Guardar_juego(CEJuego g)
    {
        if (string.IsNullOrWhiteSpace(g.Id_juego)) throw new ArgumentException("Falta el ID del juego");
        if (string.IsNullOrWhiteSpace(g.Nom_juego)) throw new ArgumentException("Falta el nombre del juego");
        if (g.Apuesta_min <= 0) throw new ArgumentException("La apuesta mínima debe ser mayor a cero");
        if (g.Apuesta_max < g.Apuesta_min) throw new ArgumentException("La apuesta máxima no puede ser menor a la mínima");
        return _datos.Guardar_juego(g);
    }

    public bool Anular_juego(CEJuego g)
    {
        if (string.IsNullOrWhiteSpace(g.Id_juego)) throw new ArgumentException("Falta el ID del juego");
        return _datos.Anular_juego(g);
    }

    public DataSet Consultar_juego(CEJuego g) => _datos.Consultar_juego(g);
    public DataSet Listar_juegos() => _datos.Listar_juegos();
}
