using CONCESIONARIA3.Entidades;
using Npgsql;
using System.Collections.Generic;

namespace CONCESIONARIA3.Repositorios
{
    public class ClienteTelefonoRepository
    {
        private readonly Conexion _conexionBD = new Conexion();

        // Listar todos los números de un cliente específico
        public List<string> ObtenerTelefonosPorCliente(string idCliente)
        {
            List<string> telefonos = new List<string>();
            using var conn = _conexionBD.ObtenerConexion();
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT nro_tel FROM cliente_telefono WHERE id_cli = @id", conn);
            cmd.Parameters.AddWithValue("id", idCliente);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                telefonos.Add(reader["nro_tel"].ToString());
            }
            return telefonos;
        }

        // Agregar un nuevo teléfono a un cliente
        public void GuardarTelefono(string idCliente, string numeroTelefono)
        {
            using var conn = _conexionBD.ObtenerConexion();
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "INSERT INTO cliente_telefono (id_cli, nro_tel) VALUES (@id, @tel)", conn);
            cmd.Parameters.AddWithValue("id", idCliente);
            cmd.Parameters.AddWithValue("tel", numeroTelefono);

            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Cliente c)
        {
            using var conn = _conexionBD.ObtenerConexion();
            conn.Open();

            string query = @"UPDATE clientes 
                     SET nombre_cli = @nombre, ap_paterno = @paterno, ap_materno = @materno, ine_cli = @ine, correo = @correo 
                     WHERE id_cli = @id";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("id", c.IdCli);
            cmd.Parameters.AddWithValue("nombre", c.Nombre);
            cmd.Parameters.AddWithValue("paterno", c.ApPaterno);
            cmd.Parameters.AddWithValue("materno", c.ApMaterno);
            cmd.Parameters.AddWithValue("ine", c.Ine);
            cmd.Parameters.AddWithValue("correo", c.Correo);

            cmd.ExecuteNonQuery();
        }

    }
}