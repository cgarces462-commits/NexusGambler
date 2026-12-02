using Microsoft.Data.SqlClient;

namespace CDatos;

public class Cconexion
{
    private readonly string _cadena;
    public Cconexion(string cadena) => _cadena = cadena;

    public SqlConnection Conectar()
    {
        var cn = new SqlConnection(_cadena);
        cn.Open();
        return cn;
    }
}
