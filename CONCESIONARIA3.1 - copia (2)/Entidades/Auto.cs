using CONCESIONARIA3._1.Entidades;

namespace CONCESIONARIA3.Entidades
{
    public class Auto
    {
        public int IdAuto { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public string Color { get; set; }
        public string NumSerie { get; set; }
        public decimal Precio { get; set; }
        public TipoAuto Tipo { get; set; }
        public EstadoAuto Estado { get; set; }

        public string Descripcion =>
            $"{Marca} {Modelo} {Año} — {Color} | ${Precio:N0}";
    }

}