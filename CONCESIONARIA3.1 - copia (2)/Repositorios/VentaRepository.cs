using CONCESIONARIA3.Entidades;
using Npgsql;
using System;
using System.Data;

namespace CONCESIONARIA3.Repositorios
{
    public class VentaRepo
    {
        private readonly Conexion _conexion = new Conexion();

        // 1. CARGAR EXCLUSIVAMENTE LOS VEHÍCULOS CON ESTADO 'Disponible'
        public DataTable ObtenerAutosDisponibles()
        {
            DataTable tabla = new DataTable();
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            // CORREGIDO: Cambiado 'agenda.autos' por 'agencia.autos'
            // También cambiamos la columna 'año' por 'año' (Postgres acepta eñes si el script se creó así,
            // pero si te da problemas, puedes usar un asterisco SELECT * para asegurar)
            string sql = @"
        SELECT id_auto AS ""ID"", 
               marca AS ""Marca"", 
               modelo AS ""Modelo"", 
               año AS ""Año"",
               precio AS ""Precio"",
               tipo AS ""Tipo""
        FROM agencia.autos 
        WHERE estado::text ILIKE 'Disponible';";

            using var cmd = new NpgsqlCommand(sql, conn);
            using var adapter = new NpgsqlDataAdapter(cmd);
            adapter.Fill(tabla);

            return tabla;
        }

        // 2. GUARDAR TRANSACCIÓN (Maestro-Detalle + Cambio de Estado del Auto)
        public void GuardarVentaCompleta(Venta v)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();
            using var trans = conn.BeginTransaction();

            try
            {
                // A. Insertar cabecera (venta) y recuperar el Folio generado
                string sqlVenta = @"
                    INSERT INTO agencia.venta (idclienteventa, idvendedorventa) 
                    VALUES (@idCli, @idVend) 
                    RETURNING folioventa;";

                int folioGenerado;
                using (var cmdVenta = new NpgsqlCommand(sqlVenta, conn, trans))
                {
                    cmdVenta.Parameters.AddWithValue("idCli", v.IdClienteVenta);
                    cmdVenta.Parameters.AddWithValue("idVend", v.IdVendedorVenta);
                    folioGenerado = Convert.ToInt32(cmdVenta.ExecuteScalar());
                }

                // B. Insertar renglones (adquisicion) sin pasar el 'contador'
                string sqlAdq = @"
                    INSERT INTO agencia.adquisicion (folioventa, idvehiculo, cantidad, descuento, total_parcial)
                    VALUES (@folio, @idVeh, @cant, @desc, @totalP);";

                // C. Actualizar estado del auto en inventario a 'Vendido'
                string sqlUpdateAuto = @"
                    UPDATE agencia.autos 
                    SET estado = 'Vendido' 
                    WHERE id_auto = @idVeh;";

                foreach (var detalle in v.Detalles)
                {
                    // Ejecutar inserción en adquisición
                    using (var cmdAdq = new NpgsqlCommand(sqlAdq, conn, trans))
                    {
                        cmdAdq.Parameters.AddWithValue("folio", folioGenerado);
                        cmdAdq.Parameters.AddWithValue("idVeh", detalle.IdVehiculo);
                        cmdAdq.Parameters.AddWithValue("cant", detalle.Cantidad);
                        cmdAdq.Parameters.AddWithValue("desc", detalle.Descuento);
                        cmdAdq.Parameters.AddWithValue("totalP", detalle.TotalParcial);
                        cmdAdq.ExecuteNonQuery();
                    }

                    // Ejecutar actualización de estado del auto
                    using (var cmdUp = new NpgsqlCommand(sqlUpdateAuto, conn, trans))
                    {
                        cmdUp.Parameters.AddWithValue("idVeh", detalle.IdVehiculo);
                        cmdUp.ExecuteNonQuery();
                    }
                }

                trans.Commit();
                v.FolioVenta = folioGenerado; // Guardamos el folio real para usar en el ticket
            }
            catch (Exception)
            {
                trans.Rollback();
                throw;
            }
        }
    }
}