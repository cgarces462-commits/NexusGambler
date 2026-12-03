namespace CEntidades;

public class CEJugador
{
    public string Id_jugador { get; set; } = "";
    public string Tip_doc { get; set; } = "";
    public string Nom_jugador { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public decimal Saldo { get; set; }
    public bool Activo { get; set; } = true;
}
