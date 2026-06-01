using CONCESIONARIA3._1.Entidades;
using CONCESIONARIA3.Entidades;
using Npgsql;
using System;
using System.Collections.Generic;

namespace CONCESIONARIA3.Repositorios
{
    public class AutoRepo
    {
        private readonly Conexion _conexion = new Conexion();

        public void Guardar(Auto a)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                INSERT INTO agencia.autos
                    (marca, modelo, año, color, num_serie, precio, tipo, estado)
                VALUES
                    (@marca, @modelo, @anio, @color, @serie, @precio, @tipo, @estado)",
                conn);

            cmd.Parameters.AddWithValue("marca", a.Marca);
            cmd.Parameters.AddWithValue("modelo", a.Modelo);
            cmd.Parameters.AddWithValue("anio", a.Año);
            cmd.Parameters.AddWithValue("color", a.Color ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("serie", a.NumSerie);
            cmd.Parameters.AddWithValue("precio", a.Precio);
            cmd.Parameters.AddWithValue("tipo", a.Tipo.ToString());
            cmd.Parameters.AddWithValue("estado", a.Estado.ToString());
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Auto a)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                UPDATE agencia.autos
                SET marca   = @marca,
                    modelo  = @modelo,
                    año     = @anio,
                    color   = @color,
                    precio  = @precio,
                    tipo    = @tipo
                WHERE id_auto = @id", conn);

            cmd.Parameters.AddWithValue("id", a.IdAuto);
            cmd.Parameters.AddWithValue("marca", a.Marca);
            cmd.Parameters.AddWithValue("modelo", a.Modelo);
            cmd.Parameters.AddWithValue("anio", a.Año);
            cmd.Parameters.AddWithValue("color", a.Color ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("precio", a.Precio);
            cmd.Parameters.AddWithValue("tipo", a.Tipo.ToString());
            cmd.ExecuteNonQuery();
        }

        public void CambiarEstado(int idAuto, EstadoAuto nuevoEstado)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                UPDATE agencia.autos
                SET estado = @estado
                WHERE id_auto = @id", conn);

            cmd.Parameters.AddWithValue("estado", nuevoEstado.ToString());
            cmd.Parameters.AddWithValue("id", idAuto);
            cmd.ExecuteNonQuery();
        }

        public Auto ObtenerPorId(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT id_auto, marca, modelo, año, color, num_serie, precio, tipo, estado 
                FROM agencia.autos 
                WHERE id_auto = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
                return MapearAuto(reader);

            return null;
        }

        public List<Auto> ListarTodos()
        {
            var lista = new List<Auto>();
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT id_auto, marca, modelo, año, color, num_serie, precio, tipo, estado 
                FROM agencia.autos 
                ORDER BY id_auto DESC", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                lista.Add(MapearAuto(reader));

            return lista;
        }

        // ── FILTRO: DISPONIBLES (Modificado explícitamente) ─────────────────
        public List<Auto> ListarDisponibles()
        {
            var lista = new List<Auto>();
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT id_auto, marca, modelo, año, color, num_serie, precio, tipo, estado 
                FROM agencia.autos
                WHERE estado = 'Disponible'
                ORDER BY id_auto DESC", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                lista.Add(MapearAuto(reader));

            return lista;
        }

        // ── FILTRO: VENDIDOS (Modificado explícitamente) ────────────────────
        public List<Auto> ListarVendidos()
        {
            var lista = new List<Auto>();
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            using var cmd = new NpgsqlCommand(@"
        SELECT id_auto, marca, modelo, año, color, num_serie, precio, tipo, estado 
        FROM agencia.autos
        WHERE estado = 'Vendido'
        ORDER BY id_auto DESC", conn);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                try
                {
                    lista.Add(MapearAuto(reader));
                }
                catch (Exception ex)
                {
                    // ¡ESTO NOS VA A DECIR LA VERDAD!
                    string valorEnBaseDatos = reader.IsDBNull(reader.GetOrdinal("estado"))
                        ? "NULO"
                        : reader.GetString(reader.GetOrdinal("estado"));

                    System.Windows.Forms.MessageBox.Show(
                        $"Error al mapear el auto Vendido.\n\n" +
                        $"El valor real en Postgres es: '{valorEnBaseDatos}'\n" +
                        $"Detalle del error: {ex.Message}",
                        "Diagnóstico Agencia Mendoza");

                    // Dejamos que continúe para ver si hay más errores
                    continue;
                }
            }

            return lista;
        }

        // Mapeador unificado y seguro por nombres de columna
        private Auto MapearAuto(NpgsqlDataReader r) => new Auto
        {
            IdAuto = r.GetInt32(r.GetOrdinal("id_auto")),
            Marca = r.GetString(r.GetOrdinal("marca")),
            Modelo = r.GetString(r.GetOrdinal("modelo")),
            Año = r.GetInt32(r.GetOrdinal("año")),
            Color = r.IsDBNull(r.GetOrdinal("color"))
                           ? null
                           : r.GetString(r.GetOrdinal("color")),
            NumSerie = r.GetString(r.GetOrdinal("num_serie")),
            Precio = r.GetDecimal(r.GetOrdinal("precio")),
            Tipo = Enum.Parse<TipoAuto>(r.GetString(r.GetOrdinal("tipo"))),
            Estado = Enum.Parse<EstadoAuto>(r.GetString(r.GetOrdinal("estado")))
        };
    }
}