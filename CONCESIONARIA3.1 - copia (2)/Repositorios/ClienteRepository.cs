using CONCESIONARIA3.Entidades;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;

namespace CONCESIONARIA3.Repositorios
{
    public class ClienteRepo
    {
        private readonly Conexion _conexion = new Conexion();

        // ── TU MÉTODO NUEVO (Para FrmAgregarCliente) ─────────────────────────
        public void GuardarClienteConTelefonos(Cliente c, List<string[]> telefonos)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var transaccion = conn.BeginTransaction();

            try
            {
                using var cmdCliente = new NpgsqlCommand(@"
                    INSERT INTO agencia.clientes (id_cli, nombre_cli, ap_paterno, ap_materno, ine_cli, correo)
                    VALUES (@id, @nombre, @apPat, @apMat, @ine, @correo)", conn, transaccion);

                cmdCliente.Parameters.AddWithValue("id", c.IdCli);
                cmdCliente.Parameters.AddWithValue("nombre", c.NombreCli);
                cmdCliente.Parameters.AddWithValue("apPat", c.ApPaterno);
                cmdCliente.Parameters.AddWithValue("apMat", c.ApMaterno);
                cmdCliente.Parameters.AddWithValue("ine", c.IneCli);
                cmdCliente.Parameters.AddWithValue("correo", c.Correo);
                cmdCliente.ExecuteNonQuery();

                foreach (var tel in telefonos)
                {
                    using var cmdTel = new NpgsqlCommand(@"
                        INSERT INTO agencia.telefonos_clientes (id_cli_tel, numero_tel, tipo_tel)
                        VALUES (@idCli, @numero, @tipo)", conn, transaccion);

                    cmdTel.Parameters.AddWithValue("idCli", c.IdCli);
                    cmdTel.Parameters.AddWithValue("numero", tel[0]);
                    cmdTel.Parameters.AddWithValue("tipo", tel[1]);
                    cmdTel.ExecuteNonQuery();
                }

                transaccion.Commit();
            }
            catch (Exception)
            {
                transaccion.Rollback();
                throw;
            }
        }

        // ── MÉTODO RECUPERADO: Buscar (Para tus otros formularios) ───────────
        public List<Cliente> Buscar(string criterio)
        {
            var lista = new List<Cliente>();
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            using var cmd = new NpgsqlCommand(@"
                SELECT id_cli, nombre_cli, ap_paterno, ap_materno, ine_cli, correo 
                FROM agencia.clientes 
                WHERE nombre_cli ILIKE @criterio OR ap_paterno ILIKE @criterio", conn);

            cmd.Parameters.AddWithValue("criterio", $"%{criterio}%");
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Cliente
                {
                    IdCli = reader.GetString(0),
                    NombreCli = reader.GetString(1),
                    ApPaterno = reader.GetString(2),
                    ApMaterno = reader.GetString(3),
                    IneCli = reader.GetString(4),
                    Correo = reader.GetString(5),
                    // Mapeo a propiedades viejas para evitar errores de compilación
                    Nombre = reader.GetString(1),
                    Ine = reader.GetString(4)
                });
            }
            return lista;
        }

        // ── MÉTODO RECUPERADO: ObtenerPorId (Para tus otros formularios) ─────
        public Cliente ObtenerPorId(string idCli)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT id_cli, nombre_cli, ap_paterno, ap_materno, ine_cli, correo 
                FROM agencia.clientes 
                WHERE id_cli = @id", conn);

            cmd.Parameters.AddWithValue("id", idCli);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Cliente
                {
                    IdCli = reader.GetString(0),
                    NombreCli = reader.GetString(1),
                    ApPaterno = reader.GetString(2),
                    ApMaterno = reader.GetString(3),
                    IneCli = reader.GetString(4),
                    Correo = reader.GetString(5),
                    Nombre = reader.GetString(1),
                    Ine = reader.GetString(4)
                };
            }
            return null;
        }

        public DataTable ObtenerClientesConResumenVentas()
        {
            DataTable tabla = new DataTable();
            using var conn = _conexion.ObtenerConexion(); // O tu método de conexión habitual
            conn.Open();

            // Esta consulta junta el ID, Nombre Completo, Correo y cuenta cuántas ventas tiene registradas
            string sql = @"
        SELECT 
            c.id_cli AS ""ID"",
            CONCAT(c.nombre_cli, ' ', c.ap_paterno, ' ', c.ap_materno) AS ""Nombre Completo"",
            c.correo AS ""Correo Electrónico"",
            COUNT(v.folioventa) AS ""Total Ventas Realizadas""
        FROM agencia.clientes c
        LEFT JOIN agencia.venta v ON c.id_cli = v.idclienteventa
        GROUP BY c.id_cli, c.nombre_cli, c.ap_paterno, c.ap_materno, c.correo
        ORDER BY ""Total Ventas Realizadas"" DESC, c.id_cli ASC;";

            using var cmd = new NpgsqlCommand(sql, conn);
            using var adapter = new NpgsqlDataAdapter(cmd);
            adapter.Fill(tabla);

            return tabla;
        }

    }
}