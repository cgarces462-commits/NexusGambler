namespace CEntidades;

public class CEJuego
{
    public string Id_juego { get; set; } = "";
    public string Nom_juego { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal Apuesta_min { get; set; }
    public decimal Apuesta_max { get; set; }
    public bool Activo { get; set; } = true;
}
