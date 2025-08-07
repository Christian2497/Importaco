using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Entities;
using AnalisisQuimicos.Core.Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalisisQuimicos.Core.Services
{
    public class ClienteService
    {
        private readonly YucodeDevelopmentJNC_AQContext _db;
        public ClienteService(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
        }
        public List<Clientes> GetAll()
        {
            return (from log in _db.Clientes where log.Deleted != true select log).ToList();
        }

        public Clientes GetClienteById(int id)
        {
            return (from log in _db.Clientes where log.Id == id select log).FirstOrDefault();
        }

        public void Update(Clientes cliente, int idUsuarioLoged)
        {
            try
            {
                DateTime fechaUpdate = DateTime.Now;
                var clienteAntesUpdate = (from log in _db.Clientes where log.Id == cliente.Id select log).FirstOrDefault();
                if (clienteAntesUpdate == null)
                {
                    return;
                }
                var clienteModificado = (Clientes)cliente.Clone();
                var noSeModifica = ComparadorCliente.CompararCliente(clienteAntesUpdate, clienteModificado);
                if (noSeModifica == false)
                {
                    //inserto en historico
                    var clienteHistorico = ComparadorCliente.CrearClienteHistorico(clienteAntesUpdate);
                    clienteHistorico.IdCliente = cliente.Id;
                    clienteHistorico.FechaBajaRegistro = fechaUpdate;
                    clienteHistorico.AddIdUser = idUsuarioLoged;
                    _db.Add(clienteHistorico);
                    _db.SaveChanges();
                    ComparadorCliente.ModificarClienteViejo(ref clienteAntesUpdate, clienteModificado);
                    clienteAntesUpdate.FechaAltaRegistro = fechaUpdate;
                    clienteAntesUpdate.AddIdUser = idUsuarioLoged;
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
        }

        public object GeUltimoUsuarioModificacion(int idCliente)
        {
            try
            {
                var registroHistorico = (from log
                                         in _db.ClientesHistorico
                                         where log.IdCliente == idCliente
                                         orderby log.FechaBajaRegistro descending
                                         select log).FirstOrDefault();
                if (registroHistorico == null)
                {
                    return null;
                }
                else
                {
                    var usuario = (from logs in _db.Usuarios where logs.Id == registroHistorico.AddIdUser select logs).FirstOrDefault();
                    return new
                    {
                        Id = usuario.Id,
                        IdPerfil = usuario.IdPerfil,
                        Nombre = usuario.Nombre,
                        Apellidos = usuario.Apellidos,
                        Telefono = usuario.Telefono,
                        Usuario = usuario.Usuario,
                        Password = usuario.Password,
                        Activo = usuario.Activo,
                        Firma = usuario.Firma,
                        FechaModificacion = registroHistorico.FechaBajaRegistro 
                    };
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Clientes Insert(Clientes cliente, int idUsuarioLoged)
        {
            try
            {
                DateTime fechaInsert = DateTime.Now;
                cliente.FechaAltaRegistro = fechaInsert;
                cliente.AddIdUser = idUsuarioLoged;
                _db.Add(cliente);
                _db.SaveChanges();
                return cliente;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<VistaClienteHistoricoInfoCompleta> GetHistoricoCliente(int idCliente)
        {
            try
            {
                return (from logs in _db.VistaClienteHistoricoInfoCompleta where logs.IdCliente == idCliente orderby logs.FechaBajaRegistro descending select logs).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async void Delete(int id, int idUsuarioLoged)
        {
            try
            {
                DateTime fechaBorrar = DateTime.Now;
                var clienteBorrar = (from log in _db.Clientes where log.Id == id select log).FirstOrDefault();
                var clienteBorrarHistorico = ComparadorCliente.CrearClienteHistorico(clienteBorrar);
                clienteBorrarHistorico.FechaBajaRegistro = fechaBorrar;
                clienteBorrarHistorico.AddIdUser = idUsuarioLoged;
                _db.Add(clienteBorrarHistorico);
                //_db.Remove(clienteBorrar);
                clienteBorrar.Deleted = true;
                _db.Update(clienteBorrar);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {

            }
        }


    }
}
