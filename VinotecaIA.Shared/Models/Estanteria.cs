using VinotecaIA.Shared.Models;

namespace VinotecaIA.Shared.Models
{
    public class Estanteria
    {
        public string IdVinoteca { get; set; } = string.Empty;
        public string IdEstanteria { get; set; } = string.Empty;
        public string Localizacion { get; set; } = string.Empty;
        public int Filas { get; set; }
        public int Columnas { get; set; }
        public string Bodega { get; set; } = string.Empty;
    }
}
