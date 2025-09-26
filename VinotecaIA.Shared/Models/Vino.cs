using System.Collections.Generic;
using VinotecaIA.Shared.Enums;
using VinotecaIA.Shared.Models;

namespace VinotecaIA.Shared.Models
{
    public class Vino
    {
        private static readonly List<Momento> MomentosPorDefecto = new();

        public string IdVino { get; set; } = string.Empty;
        public string IdVinoteca { get; set; } = string.Empty;
        public string IdEstanteria { get; set; } = string.Empty;
        public TipoEnum Tipo { get; set; }
        public ColorEnum Color { get; set; }
        public string DenominacionOrigen { get; set; } = string.Empty;
        public int AnoVendimia { get; set; }
        public int AnoEmbotellado { get; set; }
        public int AnosEnBarrica { get; set; }
        public int FilaInicio { get; set; }
        public int ColumnaInicio { get; set; }
        public List<Momento> Momentos { get; set; } = MomentosPorDefecto; 
    }
}
