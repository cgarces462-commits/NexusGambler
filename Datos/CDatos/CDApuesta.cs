using System.Data;
using Microsoft.Data.SqlClient;
using CEntidades;

namespace CDatos;

public class CDApuesta
{
    private readonly Cconexion _con;
    public CDApuesta(Cconexion con) => _con = con;

    public bool Guardar_apuesta(CEApuesta a)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("Actualizar_apuesta", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@cod_apuesta", a.Cod_apuesta);
        cmd.Parameters.AddWithValue("@fecha", a.Fecha);
        cmd.Parameters.AddWithValue("@hora", a.Hora);
        cmd.Parameters.AddWithValue("@id_jugador", a.Id_jugador);
        cmd.Parameters.AddWithValue("@id_juego", a.Id_juego);
        cmd.Parameters.AddWithValue("@monto_apostado", a.Monto_apostado);
        cmd.Parameters.AddWithValue("@resultado", a.Resultado);
        cmd.Parameters.AddWithValue("@premio", a.Premio);
        cmd.Parameters.AddWithValue("@activo", a.Activo);
        cmd.ExecuteNonQuery();
        return true;
    }

    public bool Anular_apuesta(CEApuesta a)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("anula_apuesta", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@cod_apuesta", a.Cod_apuesta);
        return cmd.ExecuteNonQuery() > 0;
    }

    public DataSet Consultar_apuesta(CEApuesta a)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("consultar_apuesta", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@cod_apuesta", a.Cod_apuesta);
        var da = new SqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    public DataSet Consultar_apuestas_jugador(CEApuesta a)
    {
        using var cn = _con.Conectar();
        using var cmd = new SqlCommand("consultar_apuestas_jugador", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@id_jugador", a.Id_jugador);
        var da = new SqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }
}
