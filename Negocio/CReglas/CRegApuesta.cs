using System.Data;
using CDatos;
using CEntidades;

namespace CReglas;

public class CRegApuesta
{
    private readonly CDApuesta _datos;
    public CRegApuesta(CDApuesta datos) => _datos = datos;

    public bool Guardar_apuesta(CEApuesta a)
    {
        if (string.IsNullOrWhiteSpace(a.Cod_apuesta)) throw new ArgumentException("Falta el código de la apuesta");
        if (string.IsNullOrWhiteSpace(a.Id_jugador)) throw new ArgumentException("Falta el ID del jugador");
        if (string.IsNullOrWhiteSpace(a.Id_juego)) throw new ArgumentException("Falta el ID del juego");
        if (a.Monto_apostado <= 0) throw new ArgumentException("El monto apostado debe ser mayor a cero");
        if (a.Premio < 0) throw new ArgumentException("El premio no puede ser negativo");
        return _datos.Guardar_apuesta(a);
    }

    public bool Anular_apuesta(CEApuesta a)
    {
        if (string.IsNullOrWhiteSpace(a.Cod_apuesta)) throw new ArgumentException("Falta el código de la apuesta");
        return _datos.Anular_apuesta(a);
    }

    public DataSet Consultar_apuesta(CEApuesta a) => _datos.Consultar_apuesta(a);
    public DataSet Consultar_apuestas_jugador(CEApuesta a) => _datos.Consultar_apuestas_jugador(a);
}
