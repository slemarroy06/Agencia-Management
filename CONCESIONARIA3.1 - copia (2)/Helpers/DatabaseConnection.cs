using Npgsql;

namespace CONCESIONARIA3.Repositorios
{
    public class Conexion
    {
        // Pon aquí los datos de tu servidor de PostgreSQL local
        string cadenaConexion = "Server=localhost;Port=5432;Database=agencia;User Id=postgres;Password=LemarroyS2006%$%$;Search Path=agencia,public;";
        // Este método te devolverá la conexión lista en cualquier parte del sistema
        public NpgsqlConnection ObtenerConexion()
        {
            return new NpgsqlConnection(cadenaConexion);
        }
    }
}
