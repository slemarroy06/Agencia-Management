using System;
using System.Data;
using Npgsql;
using CONCESIONARIA3.Repositorios;

namespace CONCESIONARIA3.Repositorios
{
    public class ReportesRepo                          // ← clase que faltaba
    {
        private readonly Conexion _conexion = new Conexion();  // ← adentro

        private object EjecutarScalar(string sql)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            return cmd.ExecuteScalar() ?? 0;
        }

        private DataTable EjecutarConsulta(string sql)
        {
            using var conn = _conexion.ObtenerConexion();
            using var adapter = new NpgsqlDataAdapter(sql, conn);
            var tabla = new DataTable();
            adapter.Fill(tabla);
            return tabla;
        }

        public string ObtenerTotalFacturado()
        {
            string sql = "SELECT COALESCE(SUM(total_parcial), 0) FROM agencia.adquisicion";
            decimal total = Convert.ToDecimal(EjecutarScalar(sql));
            return total.ToString("C", new System.Globalization.CultureInfo("es-MX"));
        }

        public string ObtenerTotalTickets()
        {
            string sql = @"SELECT COUNT(*) FROM agencia.venta
                           WHERE EXTRACT(MONTH FROM fecha) = EXTRACT(MONTH FROM CURRENT_DATE)
                             AND EXTRACT(YEAR  FROM fecha) = EXTRACT(YEAR  FROM CURRENT_DATE)";
            return Convert.ToInt64(EjecutarScalar(sql)).ToString();
        }

        public string ObtenerAutosDisponibles()
        {
            string sql = "SELECT COUNT(*) FROM agencia.autos WHERE estado = 'Disponible'";
            return Convert.ToInt64(EjecutarScalar(sql)).ToString();
        }

        public string ObtenerAutoMasVendido()
        {
            string sql = @"SELECT a.marca || ' ' || a.modelo AS auto, COUNT(*) AS ventas
                           FROM agencia.adquisicion ad
                           JOIN agencia.autos a ON ad.idvehiculo = a.id_auto
                           GROUP BY a.id_auto, a.marca, a.modelo
                           ORDER BY ventas DESC LIMIT 1";

            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
                return $"{reader["auto"]} ({reader["ventas"]} uds.)";

            return "Sin datos";
        }

        public DataTable ObtenerRankingVendedores()
        {
            string sql = @"SELECT 
                               v.id_vendedor                          AS ""ID"",
                               v.nombre_vend || ' ' || v.ap_pat       AS ""Vendedor"",
                               COUNT(vt.folioventa)                   AS ""Tickets"",
                               COALESCE(SUM(ad.total_parcial), 0)     AS ""Total vendido""
                           FROM agencia.vendedores v
                           LEFT JOIN agencia.venta       vt ON vt.idvendedorventa = v.id_vendedor
                           LEFT JOIN agencia.adquisicion ad ON ad.folioventa      = vt.folioventa
                           GROUP BY v.id_vendedor, v.nombre_vend, v.ap_pat
                           ORDER BY ""Tickets"" DESC";
            return EjecutarConsulta(sql);
        }

        public DataTable ObtenerModelosMasVendidos()
        {
            string sql = @"SELECT 
                               a.marca             AS ""Marca"",
                               a.modelo            AS ""Modelo"",
                               COUNT(*)            AS ""Unidades"",
                               SUM(ad.total_parcial) AS ""Ingresos""
                           FROM agencia.adquisicion ad
                           JOIN agencia.autos a ON ad.idvehiculo = a.id_auto
                           GROUP BY a.marca, a.modelo
                           ORDER BY ""Unidades"" DESC
                           LIMIT 10";
            return EjecutarConsulta(sql);
        }
    }
}