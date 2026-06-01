namespace CONCESIONARIA3.Entidades
{
    public class Vendedor
    {
        public string IdVendedor { get; set; }
        public string Nombre { get; set; }
        public string ApPaterno { get; set; }
        public string ApMaterno { get; set; }
        public string DniVend { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public EstadoPersona Estado { get; set; } = EstadoPersona.Activo;

        public string NombreCompleto =>
            $"{IdVendedor} — {ApPaterno} {ApMaterno}, {Nombre}";
    }
}