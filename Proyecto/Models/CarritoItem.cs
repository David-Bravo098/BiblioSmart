namespace BiblioSmart.Models
{
    public class CarritoItem
    {
        public int LibroId { get; set; }

        public string Titulo { get; set; }

        public string Autor { get; set; }

        public string? ImagenUrl { get; set; }

        // NUEVO
        public int Cantidad { get; set; } = 1;
    }
}