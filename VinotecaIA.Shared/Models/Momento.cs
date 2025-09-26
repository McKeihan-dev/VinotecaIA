using VinotecaIA.Shared.Enums;

namespace VinotecaIA.Shared.Models
{
    public class Momento
    {
        public string IdVino { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public MomentoValorEnum MomentoValor { get; set; }
    }
}
