using AnalisisQuimicos.Core.Entities;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AnalisisQuimicos.Core.Utilidades
{
    public class ComparadorCliente
    {
        public static bool CompararCliente(Clientes cliente1, Clientes cliente2)
        {
            bool res = true;
            if (cliente1.CodigoINV != cliente2.CodigoINV)
            {
                res = false;
            }
            if (cliente1.Grupo != cliente2.Grupo)
            {
                res = false;
            }
            if (cliente1.Estado != cliente2.Estado)
            {
                res = false;
            }
            if (cliente1.Alta != cliente2.Alta)
            {
                res = false;
            }
            if (cliente1.Baja != cliente2.Baja)
            {
                res = false;
            }
            if (cliente1.BajaProvisional != cliente2.BajaProvisional)
            {
                res = false;
            }
            if (cliente1.NumeroVAT != cliente2.NumeroVAT)
            {
                res = false;
            }
            if (cliente1.NifESP != cliente2.NifESP)
            {
                res = false;
            }
            if (cliente1.NombreEmpresa != cliente2.NombreEmpresa)
            {
                res = false;
            }
            if (cliente1.Direccion1 != cliente2.Direccion1)
            {
                res = false;
            }
            if (cliente1.Direccion2 != cliente2.Direccion2)
            {
                res = false;
            }
            if (cliente1.CodigoPostal != cliente2.CodigoPostal)
            {
                res = false;
            }
            if (cliente1.Ciudad != cliente2.Ciudad)
            {
                res = false;
            }
            if (cliente1.PaisESP != cliente2.PaisESP)
            {
                res = false;
            }
            if (cliente1.VIES != cliente2.VIES)
            {
                res = false;
            }
            if (cliente1.PaisENG != cliente2.PaisENG)
            {
                res = false;
            }
            if (cliente1.Cuota.ToString("F2") != cliente2.Cuota.ToString("F2"))
            {
                res = false;
            }
            if (cliente1.TerminosPago != cliente2.TerminosPago)
            {
                res = false;
            }
            if (cliente1.CuentasPorPagar != cliente2.CuentasPorPagar)
            {
                res = false;
            }
            if (cliente1.IndividuoConPoderesSuficientes != cliente2.IndividuoConPoderesSuficientes)
            {
                res = false;
            }
            if (cliente1.ObservacionesComerciales != cliente2.ObservacionesComerciales)
            {
                res = false;
            }
            if (cliente1.CaducidadCertificado != cliente2.CaducidadCertificado)
            {
                res = false;
            }
            if (cliente1.ComentarioCaducidadCertificado != cliente2.ComentarioCaducidadCertificado)
            {
                res = false;
            }
            if (cliente1.DEHU != cliente2.DEHU)
            {
                res = false;
            }
            if (cliente1.DEH_AEAT != cliente2.DEH_AEAT)
            {
                res = false;
            }
            if (cliente1.DiasCortesia != cliente2.DiasCortesia)
            {
                res = false;
            }
            if (cliente1.Renueva != cliente2.Renueva)
            {
                res = false;
            }
            if (cliente1.ObservacionesCertificadoDigital != cliente2.ObservacionesCertificadoDigital)
            {
                res = false;
            }
            return res;
        }

        public static void ModificarClienteViejo(ref Clientes clienteViejo, Clientes clienteModificado)
        {
            try
            {
                clienteViejo.CodigoINV = clienteModificado.CodigoINV;
                clienteViejo.Grupo = clienteModificado.Grupo;
                clienteViejo.Estado = clienteModificado.Estado;
                clienteViejo.Alta = clienteModificado.Alta;
                clienteViejo.Baja = clienteModificado.Baja;
                clienteViejo.BajaProvisional = clienteModificado.BajaProvisional;
                clienteViejo.NumeroVAT = clienteModificado.NumeroVAT;
                clienteViejo.NombreEmpresa = clienteModificado.NombreEmpresa;
                clienteViejo.Direccion1 = clienteModificado.Direccion1;
                clienteViejo.Direccion2 = clienteModificado.Direccion2;
                clienteViejo.CodigoPostal = clienteModificado.CodigoPostal;
                clienteViejo.Ciudad = clienteModificado.Ciudad;
                clienteViejo.PaisESP = clienteModificado.PaisESP;
                clienteViejo.VIES = clienteModificado.VIES;
                clienteViejo.PaisENG = clienteModificado.PaisENG;
                clienteViejo.Cuota = clienteModificado.Cuota;
                clienteViejo.TerminosPago = clienteModificado.TerminosPago;
                clienteViejo.CuentasPorPagar = clienteModificado.CuentasPorPagar;
                clienteViejo.IndividuoConPoderesSuficientes = clienteModificado.IndividuoConPoderesSuficientes;
                clienteViejo.ObservacionesComerciales = clienteModificado.ObservacionesComerciales;
                clienteViejo.CaducidadCertificado = clienteModificado.CaducidadCertificado;
                clienteViejo.ComentarioCaducidadCertificado = clienteModificado.ComentarioCaducidadCertificado;
                clienteViejo.DEHU = clienteModificado.DEHU;
                clienteViejo.DEH_AEAT = clienteModificado.DEH_AEAT;
                clienteViejo.DiasCortesia = clienteModificado.DiasCortesia;
                clienteViejo.Renueva = clienteModificado.Renueva;
                clienteViejo.ObservacionesCertificadoDigital = clienteModificado.ObservacionesCertificadoDigital;
                clienteViejo.ModDate = DateTime.Now;
                clienteViejo.NifESP = clienteModificado.NifESP;

            }
            catch (Exception ex)
            {

            }

        }

        public static ClientesHistorico CrearClienteHistorico(Clientes clienteModificado)
        {
            try
            {
                ClientesHistorico clienteViejo = new ClientesHistorico();
                clienteViejo.CodigoINV = clienteModificado.CodigoINV;
                clienteViejo.Grupo = clienteModificado.Grupo;
                clienteViejo.Estado = clienteModificado.Estado;
                clienteViejo.Alta = clienteModificado.Alta;
                clienteViejo.Baja = clienteModificado.Baja;
                clienteViejo.BajaProvisional = clienteModificado.BajaProvisional;
                clienteViejo.NumeroVAT = clienteModificado.NumeroVAT;
                clienteViejo.NombreEmpresa = clienteModificado.NombreEmpresa;
                clienteViejo.Direccion1 = clienteModificado.Direccion1;
                clienteViejo.Direccion2 = clienteModificado.Direccion2;
                clienteViejo.CodigoPostal = clienteModificado.CodigoPostal;
                clienteViejo.Ciudad = clienteModificado.Ciudad;
                clienteViejo.PaisESP = clienteModificado.PaisESP;
                clienteViejo.VIES = clienteModificado.VIES;
                clienteViejo.PaisENG = clienteModificado.PaisENG;
                clienteViejo.Cuota = clienteModificado.Cuota;
                clienteViejo.TerminosPago = clienteModificado.TerminosPago;
                clienteViejo.CuentasPorPagar = clienteModificado.CuentasPorPagar;
                clienteViejo.IndividuoConPoderesSuficientes = clienteModificado.IndividuoConPoderesSuficientes;
                clienteViejo.ObservacionesComerciales = clienteModificado.ObservacionesComerciales;
                clienteViejo.CaducidadCertificado = clienteModificado.CaducidadCertificado;
                clienteViejo.ComentarioCaducidadCertificado = clienteModificado.ComentarioCaducidadCertificado;
                clienteViejo.DEHU = clienteModificado.DEHU;
                clienteViejo.DEH_AEAT = clienteModificado.DEH_AEAT;
                clienteViejo.DiasCortesia = clienteModificado.DiasCortesia;
                clienteViejo.Renueva = clienteModificado.Renueva;
                clienteViejo.ObservacionesCertificadoDigital = clienteModificado.ObservacionesCertificadoDigital;
                //clienteViejo.AddDate = DateTime.Now;
                clienteViejo.NifESP = clienteModificado.NifESP;
                clienteViejo.FechaAltaRegistro = clienteModificado.FechaAltaRegistro;
                return clienteViejo;

            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
