using SW.Tools.Entities.Cancelacion;
using System;

namespace SW.Tools.Helpers
{
    /// <summary>
    /// Determina el RFC del PAC que envia la solicitud (atributo RfcPacEnviaSolicitud) segun el ambiente.
    /// </summary>
    internal static class PacEnviaSolicitud
    {
        internal const string RfcProduccion = "ICA050422AA6";
        internal const string RfcPruebas = "SPR190613I52";

        internal static string ObtenerRfc(Ambiente ambiente)
        {
            switch (ambiente)
            {
                case Ambiente.Productivo:
                    return RfcProduccion;
                case Ambiente.Pruebas:
                    return RfcPruebas;
                default:
                    throw new Exception("Ambiente invalido.", new Exception("El ambiente indicado no es valido. Los valores permitidos son Ambiente.Productivo y Ambiente.Pruebas."));
            }
        }
    }
}
