using System.Data;
using Microsoft.Data.SqlClient;
using CEntidades;

namespace CDatos;

public class CDJuego
{
    private readonly Cconexion _con;
    public CDJuego(Cconexion con) => _con = con;

    public bool Guardar_juego(CEJuego g)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("Actualizar_juego", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@id_juego", g.Id_juego);
        cmd.Parameters.AddWithValue("@nom_juego", g.Nom_juego);
        cmd.Parameters.AddWithValue("@categoria", g.Categoria);
        cmd.Parameters.AddWithValue("@apuesta_min", g.Apuesta_min);
        cmd.Parameters.AddWithValue("@apuesta_max", g.Apuesta_max);
        cmd.Parameters.AddWithValue("@activo", g.Activo);
        cmd.ExecuteNonQuery();
        return true;
    }

    public bool Anular_juego(CEJuego g)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("anula_juego", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@id_juego", g.Id_juego);
        return cmd.ExecuteNonQuery() > 0;
    }

    public DataSet Consultar_juego(CEJuego g)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("consultar_juego", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@id_juego", g.Id_juego);
        var da = new SqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    public DataSet Listar_juegos()
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("listar_juegos", cn) { CommandType = CommandType.StoredProcedure };
        var da = new SqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }
}
