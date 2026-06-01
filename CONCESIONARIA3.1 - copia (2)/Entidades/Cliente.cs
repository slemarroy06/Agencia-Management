using System;

namespace CONCESIONARIA3.Entidades
{
    public class Cliente
    {
        // Propiedades para tu nuevo formulario
        public string IdCli { get; set; }
        public string NombreCli { get; set; }
        public string ApPaterno { get; set; }
        public string ApMaterno { get; set; }
        public string IneCli { get; set; }
        public string Correo { get; set; }

        // COMPATIBILIDAD: Estas propiedades las buscan tus otros formularios viejos
        public string Nombre { get; set; }
        public string Ine { get; set; }
    }
}