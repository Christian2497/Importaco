using AnalisisQuimicos.Core.Entities;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AnalisisQuimicos.Core.Utilidades
{
    public class ComparadorUsuario
    {
        public static bool CompararUsuario(Usuarios usuario1, Usuarios usuario2)
        {
            bool res = true;
            if (usuario1.IdPerfil != usuario2.IdPerfil)
            {
                res = false;
            }
            if (usuario1.Nombre != usuario2.Nombre)
            {
                res = false;
            }
            if (usuario1.Apellidos != usuario2.Apellidos)
            {
                res = false;
            }
            if (usuario1.Telefono != usuario2.Telefono)
            {
                res = false;
            }
            if (usuario1.Usuario != usuario2.Usuario)
            {
                res = false;
            }

            if (usuario1.Password != usuario2.Password)
            {
                res = false;
            }
            if (usuario1.Activo != usuario2.Activo)
            {
                res = false;
            }
            if (usuario1.Firma != usuario2.Firma)
            {
                res = false;
            }
            if (usuario1.SesionesPermitidas != usuario2.SesionesPermitidas)
            {
                res = false;
            }
            if (usuario1.SesionesAbiertas != usuario2.SesionesAbiertas)
            {
                res = false;
            }
            return res;
        }

        public static void ModificarUsuarioViejo(ref Usuarios usuarioViejo, Usuarios usuarioModificado)
        {
            try
            {
                usuarioViejo.IdPerfil = usuarioModificado.IdPerfil;
                usuarioViejo.Nombre = usuarioModificado.Nombre;
                usuarioViejo.Apellidos = usuarioModificado.Apellidos;
                usuarioViejo.Telefono = usuarioModificado.Telefono;
                usuarioViejo.Usuario = usuarioModificado.Usuario;
                usuarioViejo.Password = usuarioModificado.Password;
                usuarioViejo.Activo = usuarioModificado.Activo;
                usuarioViejo.Firma = usuarioModificado.Firma;
                usuarioViejo.SesionesPermitidas = usuarioModificado.SesionesPermitidas;
                usuarioViejo.SesionesAbiertas = usuarioModificado.SesionesAbiertas;
                usuarioViejo.FechaAltaRegistro = usuarioModificado.FechaAltaRegistro;
                usuarioViejo.FechaBajaRegistro = usuarioModificado.FechaBajaRegistro;
                //clienteViejo.CodigoINV = clienteModificado.CodigoINV;
                //clienteViejo.Grupo = clienteModificado.Grupo;
                //clienteViejo.Estado = clienteModificado.Estado;
                //clienteViejo.Alta = clienteModificado.Alta;
                //clienteViejo.Baja = clienteModificado.Baja;
                //clienteViejo.BajaProvisional = clienteModificado.BajaProvisional;
                //clienteViejo.NumeroVAT = clienteModificado.NumeroVAT;
                //clienteViejo.NombreEmpresa = clienteModificado.NombreEmpresa;
                //clienteViejo.Direccion1 = clienteModificado.Direccion1;
                //clienteViejo.Direccion2 = clienteModificado.Direccion2;
                //clienteViejo.CodigoPostal = clienteModificado.CodigoPostal;
                //clienteViejo.Ciudad = clienteModificado.Ciudad;
                //clienteViejo.PaisESP = clienteModificado.PaisESP;
                //clienteViejo.VIES = clienteModificado.VIES;
                //clienteViejo.PaisENG = clienteModificado.PaisENG;
                //clienteViejo.Cuota = clienteModificado.Cuota;
                //clienteViejo.TerminosPago = clienteModificado.TerminosPago;
                //clienteViejo.CuentasPorPagar = clienteModificado.CuentasPorPagar;
                //clienteViejo.IndividuoConPoderesSuficientes = clienteModificado.IndividuoConPoderesSuficientes;
                //clienteViejo.ObservacionesComerciales = clienteModificado.ObservacionesComerciales;
                //clienteViejo.CaducidadCertificado = clienteModificado.CaducidadCertificado;
                //clienteViejo.ComentarioCaducidadCertificado = clienteModificado.ComentarioCaducidadCertificado;
                //clienteViejo.DEHU = clienteModificado.DEHU;
                //clienteViejo.DEH_AEAT = clienteModificado.DEH_AEAT;
                //clienteViejo.DiasCortesia = clienteModificado.DiasCortesia;
                //clienteViejo.Renueva = clienteModificado.Renueva;
                //clienteViejo.ObservacionesCertificadoDigital = clienteModificado.ObservacionesCertificadoDigital;
                //clienteViejo.ModDate = DateTime.Now;
                //clienteViejo.NifESP = clienteModificado.NifESP;

            }
            catch (Exception ex)
            {

            }

        }

        public static UsuariosHistorico CrearUsuarioHistorico(Usuarios usuario)
        {
            try
            {

                return new UsuariosHistorico
                {
                    IdPerfil = usuario.IdPerfil,
                    Nombre = usuario.Nombre,
                    Apellidos = usuario.Apellidos,
                    Telefono = usuario.Telefono,
                    Usuario = usuario.Usuario,
                    Password = usuario.Password,
                    Activo = usuario.Activo,
                    Firma = usuario.Firma,
                    SesionesPermitidas = usuario.SesionesPermitidas,
                    SesionesAbiertas = usuario.SesionesAbiertas,
                    FechaAltaRegistro = usuario.FechaAltaRegistro,
                    FechaBajaRegistro = usuario.FechaBajaRegistro
                };
                //ClientesHistorico clienteViejo = new ClientesHistorico();
                //clienteViejo.CodigoINV = clienteModificado.CodigoINV;
                //clienteViejo.Grupo = clienteModificado.Grupo;
                //clienteViejo.Estado = clienteModificado.Estado;
                //clienteViejo.Alta = clienteModificado.Alta;
                //clienteViejo.Baja = clienteModificado.Baja;
                //clienteViejo.BajaProvisional = clienteModificado.BajaProvisional;
                //clienteViejo.NumeroVAT = clienteModificado.NumeroVAT;
                //clienteViejo.NombreEmpresa = clienteModificado.NombreEmpresa;
                //clienteViejo.Direccion1 = clienteModificado.Direccion1;
                //clienteViejo.Direccion2 = clienteModificado.Direccion2;
                //clienteViejo.CodigoPostal = clienteModificado.CodigoPostal;
                //clienteViejo.Ciudad = clienteModificado.Ciudad;
                //clienteViejo.PaisESP = clienteModificado.PaisESP;
                //clienteViejo.VIES = clienteModificado.VIES;
                //clienteViejo.PaisENG = clienteModificado.PaisENG;
                //clienteViejo.Cuota = clienteModificado.Cuota;
                //clienteViejo.TerminosPago = clienteModificado.TerminosPago;
                //clienteViejo.CuentasPorPagar = clienteModificado.CuentasPorPagar;
                //clienteViejo.IndividuoConPoderesSuficientes = clienteModificado.IndividuoConPoderesSuficientes;
                //clienteViejo.ObservacionesComerciales = clienteModificado.ObservacionesComerciales;
                //clienteViejo.CaducidadCertificado = clienteModificado.CaducidadCertificado;
                //clienteViejo.ComentarioCaducidadCertificado = clienteModificado.ComentarioCaducidadCertificado;
                //clienteViejo.DEHU = clienteModificado.DEHU;
                //clienteViejo.DEH_AEAT = clienteModificado.DEH_AEAT;
                //clienteViejo.DiasCortesia = clienteModificado.DiasCortesia;
                //clienteViejo.Renueva = clienteModificado.Renueva;
                //clienteViejo.ObservacionesCertificadoDigital = clienteModificado.ObservacionesCertificadoDigital;
                ////clienteViejo.AddDate = DateTime.Now;
                //clienteViejo.NifESP = clienteModificado.NifESP;
                //clienteViejo.FechaAltaRegistro = clienteModificado.FechaAltaRegistro;
                //return clienteViejo;

            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
