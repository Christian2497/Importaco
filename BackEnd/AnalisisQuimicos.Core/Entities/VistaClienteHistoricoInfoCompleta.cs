using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Entities
{
    public class VistaClienteHistoricoInfoCompleta: BaseEntity
    {
        public int IdCliente { get; set; }
        public string CodigoINV { get; set; }
        public string Grupo { get; set; }
        public string Estado { get; set; }
        public DateTime? Alta { get; set; }
        public DateTime? Baja { get; set; }
        public bool BajaProvisional { get; set; }
        public string NumeroVAT { get; set; }
        public string NifESP { get; set; }
        public string NombreEmpresa { get; set; }
        public string Direccion1 { get; set; }
        public string Direccion2 { get; set; }
        public string CodigoPostal { get; set; }
        public string Ciudad { get; set; }
        public string PaisESP { get; set; }
        public string VIES { get; set; }
        public string PaisENG { get; set; }
        public decimal Cuota { get; set; }
        public string TerminosPago { get; set; }
        public string CuentasPorPagar { get; set; }
        public string IndividuoConPoderesSuficientes { get; set; }
        public string ObservacionesComerciales { get; set; }
        public DateTime? CaducidadCertificado { get; set; }
        public string ComentarioCaducidadCertificado { get; set; }
        public string DEHU { get; set; }
        public string DEH_AEAT { get; set; }
        public string DiasCortesia { get; set; }
        public string Renueva { get; set; }
        public string ObservacionesCertificadoDigital { get; set; }
        public DateTime? FechaAltaRegistro { get; set; }
        public DateTime? FechaBajaRegistro { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
    }
}
