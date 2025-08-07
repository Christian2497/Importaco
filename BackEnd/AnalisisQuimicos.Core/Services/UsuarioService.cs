using AnalisisQuimicos.Core.Entities;
using AnalisisQuimicos.Core.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AnalisisQuimicos.Core.Interfaces;
using AnalisisQuimicos.Core.Exceptions;
using AnalisisQuimicos.Core.Utilidades;

namespace AnalisisQuimicos.Core.Services
{
    public class UsuarioService : IUsuarioService
    {
        private YucodeDevelopmentJNC_AQContext _db;
        public UsuarioService(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
        }

        public List<Usuarios> GetUsuarios()
        {
            var usuarios = (from logs in _db.Usuarios orderby logs.Id select logs).ToList();
            return usuarios;
        }
        public async Task<bool> DeleteUsuario(int id, int idUsuarioLoged)
        {

            return true;
        }

        public async Task<Usuarios> GetUsuario(int id)
        {
            return null;
        }

        public async Task InsertUsuario(Usuarios usuario, int idUsuarioLoged)
        {
            usuario.AddIdUser = idUsuarioLoged;
            usuario.SesionesAbiertas = 0;
            usuario.SesionesPermitidas = 2;
            usuario.FechaAltaRegistro = DateTime.Now;
            usuario.IdPerfil = 1;
            _db.Add(usuario);
            _db.SaveChanges();
        }

        public async Task<bool> UpdateUsuario(Usuarios usuario, int idUsuarioLoged)
        {
            try
            {
                DateTime fechaUpdate = DateTime.Now;
                var usuarioAntesUpdate = (from log in _db.Usuarios where log.Id == usuario.Id select log).FirstOrDefault();
                if (usuarioAntesUpdate == null)
                {
                    return false;
                }
                var usuarioModificado = (Usuarios)usuario.Clone();
                var noSeModifica = ComparadorUsuario.CompararUsuario(usuarioAntesUpdate, usuarioModificado);
                if (noSeModifica == false)
                {
                    //inserto en historico
                    var usuarioHistorico = ComparadorUsuario.CrearUsuarioHistorico(usuarioAntesUpdate);
                    usuarioHistorico.IdUsuario = usuarioModificado.Id;
                    usuarioHistorico.FechaBajaRegistro = fechaUpdate;
                    usuarioHistorico.AddIdUser = idUsuarioLoged;
                    _db.Add(usuarioHistorico);
                    _db.SaveChanges();
                    ComparadorUsuario.ModificarUsuarioViejo(ref usuarioAntesUpdate, usuarioModificado);
                    usuarioAntesUpdate.FechaAltaRegistro = fechaUpdate;
                    usuarioAntesUpdate.AddIdUser = idUsuarioLoged;
                    _db.SaveChanges();
                }


                //var clienteAntesUpdate = await _clienteService.GetById(cliente.Id);
                //var cliente = _mapper.Map<Clientes>(cliente);
                //var x = ComparadorCliente.CompararCliente(clienteAntesUpdate, cliente);
                //clienteAntesUpdate = null;

                //_clienteService.Update(cliente);
            }
            catch (Exception ex)
            {

            }
            return true;
        }

        public List<UsuariosSesionesHistorico> getHistoricoSesiones(int idUsuario)
        {
            try
            {
                return (from logs in _db.UsuariosSesionesHistorico
                        where logs.IdUsuario == idUsuario
                        orderby logs.Id descending
                        select logs).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<UsuariosHistorico> getHistorico(int idUsuario)
        {
            try
            {
                return (from logs in _db.UsuariosHistorico 
                        where logs.IdUsuario == idUsuario 
                        orderby logs.FechaBajaRegistro descending 
                        select logs).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<Usuarios> GetLoginByCredentials(UserLogin userLogin)
        {
            return (from log in _db.Usuarios where log.Usuario == userLogin.User select log).FirstOrDefault();
        }

        public async Task RegisterUser(Usuarios usuario)
        {
            
        }
    }
}
