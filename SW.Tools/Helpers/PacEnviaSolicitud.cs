using System;

namespace SW.Tools.Helpers
{
    /// <summary>
    /// Determina el RFC del PAC que envia la solicitud (atributo RfcPacEnviaSolicitud) segun el ambiente,
    /// que se identifica por la URL del servicio.
    /// </summary>
    internal static class PacEnviaSolicitud
    {
        internal const string RfcProduccion = "ICA050422AA6";
        internal const string RfcPruebas = "SPR190613I52";
        internal const string HostProduccion = "services.sw.com.mx";
        internal const string HostPruebas = "services.test.sw.com.mx";

        internal static string ObtenerRfc(string url)
        {
            const string urlsValidas = "Las URL validas son https://services.test.sw.com.mx (pruebas) y https://services.sw.com.mx (productivo).";
            if (String.IsNullOrWhiteSpace(url))
            {
                throw new Exception("Parametros incompletos.", new Exception("Es necesaria la URL del servicio para determinar el ambiente. " + urlsValidas));
            }
            string value = url.Trim();
            if (!value.Contains("://"))
            {
                value = "https://" + value;
            }
            Uri uri;
            if (!Uri.TryCreate(value, UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new Exception("URL invalida.", new Exception("La URL del servicio no tiene un formato valido. " + urlsValidas));
            }
            if (String.Equals(uri.Host, HostPruebas, StringComparison.OrdinalIgnoreCase))
            {
                return RfcPruebas;
            }
            if (String.Equals(uri.Host, HostProduccion, StringComparison.OrdinalIgnoreCase))
            {
                return RfcProduccion;
            }
            throw new Exception("URL no reconocida.", new Exception("No fue posible determinar el ambiente a partir de la URL indicada. " + urlsValidas));
        }
    }
}
