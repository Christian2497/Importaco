using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using AnalisisQuimicos.Core.Models;

namespace AnalisisQuimicos.Core.Services
{
    public class UsuariosSesionesHistoricoService
    {
        private readonly YucodeDevelopmentJNC_AQContext _db;
        public UsuariosSesionesHistoricoService(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
        }
        public List<UsuariosSesionesHistorico> GetHistoricoPorIdUsuario(int idUsuario)
        {
            return (from log in _db.UsuariosSesionesHistorico
                    where log.IdUsuario == idUsuario
                    orderby log.FechaLogin descending
                    select log).ToList();
        }

        public bool ActualizarUsuariosSesionesHistorico(UsuariosSesionesHistorico sesion)
        {
            try
            {
                _db.UsuariosSesionesHistorico.Update(sesion);
                _db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public int CrearRegistroSesion(DatosLogin datos)
        {
            try
            {
                var usuario = (from log in _db.Usuarios where log.Id == datos.IdUsuario select log).FirstOrDefault();

                if (usuario.SesionesAbiertas < usuario.SesionesPermitidas )
                {
                    UsuariosSesionesHistorico nuevoRegistro = new UsuariosSesionesHistorico
                    {
                        IdUsuario = datos.IdUsuario,
                        FechaLogin = DateTime.Now,
                        Navegador = datos.Navegador,
                        SistemaOperativo = datos.SistemaOperativo,
                        Dispositivo = datos.Dispositivo,
                        MotivoLogout = datos.MotivoLogout
                    };
                    usuario.SesionesAbiertas++;
                    _db.Update(usuario);
                    _db.Add(nuevoRegistro);
                    _db.SaveChanges();
                    return nuevoRegistro.Id;
                }
                else
                {
                    return -100;
                }
            }
            catch (Exception ex)
            {
                return -200;
            }
        }

        public bool FinalizarRegistroSesion(int idLogin, string motivo)
        {
            try
            {

                var registroCerrado = (from log in _db.UsuariosSesionesHistorico where log.Id == idLogin select log).FirstOrDefault();
                if (registroCerrado == null)
                {
                    return false;
                }
                registroCerrado.FechaLogout = DateTime.Now;
                registroCerrado.MotivoLogout = motivo;

                var usuario = (from log in _db.Usuarios where log.Id == registroCerrado.IdUsuario select log).FirstOrDefault();
                if (usuario != null)
                {
                    usuario.SesionesAbiertas--;
                    _db.Update(usuario);
                }


                _db.Update(registroCerrado);
                _db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
