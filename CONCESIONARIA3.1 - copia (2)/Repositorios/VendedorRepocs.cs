using CONCESIONARIA3.Entidades;
using Npgsql;
using System.Collections.Generic;

namespace CONCESIONARIA3.Repositorios
{
    public class VendedorRepo
    {
        private readonly Conexion _conexion = new Conexion();

        // ── Listar solo activos (para el ComboBox de FrmCaja) ──────────────
        public List<Vendedor> ListarActivos()
        {
            var lista = new List<Vendedor>();

            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT id_vendedor, nombre_vend, ap_pat, ap_mat,
                       dni_vend, telefono, correo, estado
                FROM agencia.vendedores
                WHERE estado = 'Activo'
                ORDER BY ap_pat, nombre_vend", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapearVendedor(reader));

            return lista;
        }

        // ── Listar todos (para administración) ────────────────────────────
        public List<Vendedor> ListarTodos()
        {
            var lista = new List<Vendedor>();

            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT id_vendedor, nombre_vend, ap_pat, ap_mat,
                       dni_vend, telefono, correo, estado
                FROM agencia.vendedores
                ORDER BY ap_pat, nombre_vend", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapearVendedor(reader));

            return lista;
        }

        // ── Obtener por ID ─────────────────────────────────────────────────
        public Vendedor ObtenerPorId(string id)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT id_vendedor, nombre_vend, ap_pat, ap_mat,
                       dni_vend, telefono, correo, estado
                FROM agencia.vendedores
                WHERE id_vendedor = @id", conn);

            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
                return MapearVendedor(reader);

            return null;
        }

        // ── Guardar nuevo vendedor ─────────────────────────────────────────

        public void Guardar(Vendedor v)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                INSERT INTO agencia.vendedores
                    (id_vendedor, nombre_vend, ap_pat, ap_mat,
                     dni_vend, telefono, correo, estado)
                VALUES
                    (@id, @nombre, @apPat, @apMat,
                     @dni, @tel, @correo, @estado)", conn);

            cmd.Parameters.AddWithValue("id", v.IdVendedor);
            cmd.Parameters.AddWithValue("nombre", v.Nombre);
            cmd.Parameters.AddWithValue("apPat", v.ApPaterno);
            cmd.Parameters.AddWithValue("apMat", v.ApMaterno);
            cmd.Parameters.AddWithValue("dni", v.DniVend);
            cmd.Parameters.AddWithValue("tel", v.Telefono ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("correo", v.Correo ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("estado", v.Estado.ToString());
            cmd.ExecuteNonQuery();
        }

        // ── Cambiar estado Activo/Inactivo ─────────────────────────────────
        public void CambiarEstado(string idVendedor, EstadoPersona nuevoEstado)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                UPDATE agencia.vendedores
                SET estado = @estado
                WHERE id_vendedor = @id", conn);

            cmd.Parameters.AddWithValue("estado", nuevoEstado.ToString());
            cmd.Parameters.AddWithValue("id", idVendedor);
            cmd.ExecuteNonQuery();
        }

        // ── Mapeo reader → objeto Vendedor ─────────────────────────────────
        private Vendedor MapearVendedor(NpgsqlDataReader r) => new Vendedor
        {
            IdVendedor = r.GetString(r.GetOrdinal("id_vendedor")),
            Nombre = r.GetString(r.GetOrdinal("nombre_vend")),
            ApPaterno = r.GetString(r.GetOrdinal("ap_pat")),
            ApMaterno = r.GetString(r.GetOrdinal("ap_mat")),
            DniVend = r.GetString(r.GetOrdinal("dni_vend")),
            Telefono = r.IsDBNull(r.GetOrdinal("telefono"))
                             ? null
                             : r.GetString(r.GetOrdinal("telefono")),
            Correo = r.IsDBNull(r.GetOrdinal("correo"))
                             ? null
                             : r.GetString(r.GetOrdinal("correo")),
            Estado = System.Enum.Parse<EstadoPersona>(
                             r.GetString(r.GetOrdinal("estado")))
        };

        public void Actualizar(Vendedor v)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string query = @"UPDATE vendedor 
                     SET nombre_vend = @nombre, ap_paterno = @paterno, ap_materno = @materno, ine_vend = @ine, correo = @correo, estado = @estado 
                     WHERE id_vend = @id";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("id", v.IdVendedor);
            cmd.Parameters.AddWithValue("nombre", v.Nombre);
            cmd.Parameters.AddWithValue("paterno", v.ApPaterno);
            cmd.Parameters.AddWithValue("materno", v.ApMaterno);
            cmd.Parameters.AddWithValue("ine", v.DniVend);
            cmd.Parameters.AddWithValue("correo", v.Correo);
            cmd.Parameters.AddWithValue("estado", v.Estado.ToString());

            cmd.ExecuteNonQuery();
        }

    }
}