using AnalisisQuimicos.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AnalisisQuimicos.Core.Data;
using System.Linq;

namespace AnalisisQuimicos.Core.Services
{
    public class ClientesContactosService
    {
        private readonly YucodeDevelopmentJNC_AQContext _db;
        public ClientesContactosService(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
        }

        public List<ClientesContactos> GetAll()
        {
            return (from log in _db.ClientesContactos select log).ToList();
        }
        public List<ClientesContactos> GetById(int id)
        {
            return (from logs in _db.ClientesContactos where logs.IdCliente == id select logs).ToList();
        }

        public object GetHistoricoById(int id)
        {
            return (from logs in _db.ClientesContactosHistorico where logs.IdCliente == id orderby logs.FechaBajaRegistro descending select logs).ToList();
        }

        public object GeUltimoUsuarioModificacion(int idCliente)
        {
            try
            {
                var registroHistorico = (from log
                                         in _db.ClientesContactosHistorico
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
    }
}
