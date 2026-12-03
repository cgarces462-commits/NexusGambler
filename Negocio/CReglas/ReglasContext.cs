using CDatos;

namespace CReglas;

/// <summary>
/// Punto de entrada de la capa de reglas para inicializar los servicios de negocio
/// sin que la capa de presentación dependa directamente de CDatos.
/// </summary>
public sealed class ReglasContext
{
    private readonly Cconexion _conexion;

    public ReglasContext(string connectionString)
    {
        _conexion = new Cconexion(connectionString);
    }

    public CRegJugador CrearRegJugador() => new(new CDJugador(_conexion));
    public CRegJuego CrearRegJuego() => new(new CDJuego(_conexion));
    public CRegApuesta CrearRegApuesta() => new(new CDApuesta(_conexion));
    public CRegArcade CrearRegArcade() => new(CrearRegJugador(), CrearRegJuego(), CrearRegApuesta());
}
