using System.ComponentModel;

namespace VinotecaIA.Shared.Enums
{
    public enum TipoEnum
    {
        [Description("Vino Joven")]
        VinoJoven,
        [Description("Crianza")]
        Crianza,
        [Description("Reserva")]
        Reserva,
        [Description("Gran Reserva")]
        GranReserva
    }
}