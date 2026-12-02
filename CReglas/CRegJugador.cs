using System.Data;
using CDatos;
using CEntidades;

namespace CReglas;

public class CRegJugador
{
    private readonly CDJugador _datos;
    public CRegJugador(CDJugador datos) => _datos = datos;

    public bool Guardar_jugador(CEJugador j)
    {
        if (string.IsNullOrWhiteSpace(j.Id_jugador)) throw new ArgumentException("Falta el ID del jugador");
        if (string.IsNullOrWhiteSpace(j.Nom_jugador)) throw new ArgumentException("Falta el nombre del jugador");
        if (j.Saldo < 0) throw new ArgumentException("El saldo no puede ser negativo");
        return _datos.Guardar_jugador(j);
    }

    public bool Anular_jugador(CEJugador j)
    {
        if (string.IsNullOrWhiteSpace(j.Id_jugador)) throw new ArgumentException("Falta el ID del jugador");
        return _datos.Anular_jugador(j);
    }

    public DataSet Consultar_jugador(CEJugador j) => _datos.Consultar_jugador(j);
    public DataSet Listar_jugadores() => _datos.Listar_jugadores();
}
