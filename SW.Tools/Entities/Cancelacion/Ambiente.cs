namespace SW.Tools.Entities.Cancelacion
{
    /// <summary>
    /// Ambiente al que se enviará el xml de aceptación/rechazo. Determina el RFC del PAC (RfcPacEnviaSolicitud).
    /// </summary>
    public enum Ambiente
    {
        /// <summary>
        /// Ambiente productivo (RfcPacEnviaSolicitud ICA050422AA6). Es el valor por defecto.
        /// </summary>
        Productivo,
        /// <summary>
        /// Ambiente de pruebas (RfcPacEnviaSolicitud SPR190613I52).
        /// </summary>
        Pruebas
    }
}
