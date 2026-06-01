using System;
using System.Collections.Generic;

namespace CONCESIONARIA3.Entidades
{
    public class Venta
    {
        public int FolioVenta { get; set; } // SERIAL en Postgres
        public string IdClienteVenta { get; set; }
        public string IdVendedorVenta { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }

        // Lista de los vehículos agregados a esta venta
        public List<Adquisicion> Detalles { get; set; } = new List<Adquisicion>();
    }
}