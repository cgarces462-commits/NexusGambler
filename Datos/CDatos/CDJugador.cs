using System.Data;
using Microsoft.Data.SqlClient;
using CEntidades;

namespace CDatos;

public class CDJugador
{
    private readonly Cconexion _con;
    public CDJugador(Cconexion con) => _con = con;

    public bool Guardar_jugador(CEJugador j)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("Actualizar_jugador", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@id_jugador", j.Id_jugador);
        cmd.Parameters.AddWithValue("@tip_doc", j.Tip_doc);
        cmd.Parameters.AddWithValue("@nom_jugador", j.Nom_jugador);
        cmd.Parameters.AddWithValue("@correo", j.Correo);
        cmd.Parameters.AddWithValue("@telefono", j.Telefono);
        cmd.Parameters.AddWithValue("@saldo", j.Saldo);
        cmd.Parameters.AddWithValue("@activo", j.Activo);
        cmd.ExecuteNonQuery();
        return true;
    }

    public bool Anular_jugador(CEJugador j)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("anula_jugador", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@id_jugador", j.Id_jugador);
        return cmd.ExecuteNonQuery() > 0;
    }

    public DataSet Consultar_jugador(CEJugador j)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("consultar_jugador", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@id_jugador", j.Id_jugador);
        var da = new SqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    public DataSet Listar_jugadores()
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("listar_jugadores", cn) { CommandType = CommandType.StoredProcedure };
        var da = new SqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }
}
