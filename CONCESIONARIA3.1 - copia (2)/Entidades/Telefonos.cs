namespace CONCESIONARIA3.Entidades
{
    public class Telefono
    {
        // SERIAL en Postgres equivale a un 'int' en C#
        public int IdTel { get; set; }

        // VARCHAR(8) equivale a 'string'
        public string IdCliTel { get; set; }

        // dom_telefono (que al final es texto) equivale a 'string'
        public string NumeroTel { get; set; }

        // dom_tipo_tel (para saber si es Celular, Fijo, etc.) equivale a 'string'
        public string TipoTel { get; set; }
    }
}
