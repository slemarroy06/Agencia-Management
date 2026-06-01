namespace CONCESIONARIA3.Entidades
{
    public class Adquisicion
    {
        public int FolioVenta { get; set; }
        public int Contador { get; set; } // Lo calcula el TRIGGER automáticamente
        public int IdVehiculo { get; set; }
        public int Cantidad { get; set; }
        public decimal Descuento { get; set; }
        public decimal TotalParcial { get; set; }

        // Propiedad auxiliar para renderizar el nombre/modelo en tu DataGridView
        public string DescripcionAuto { get; set; }
    }
}