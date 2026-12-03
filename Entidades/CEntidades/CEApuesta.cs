namespace CEntidades;

public class CEApuesta
{
    public string Cod_apuesta { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Today;
    public TimeSpan Hora { get; set; }
    public string Id_jugador { get; set; } = "";
    public string Id_juego { get; set; } = "";
    public decimal Monto_apostado { get; set; }
    public string Resultado { get; set; } = "";
    public decimal Premio { get; set; }
    public bool Activo { get; set; } = true;
}
