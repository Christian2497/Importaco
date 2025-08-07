using AnalisisQuimicos.Api.Responses;
using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Entities;
using AnalisisQuimicos.Core.Interfaces;
using AnalisisQuimicos.Core.Services;
using AnalisisQuimicos.Core.Utilidades;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace AnalisisQuimicos.Api.Controllers
{

    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesContactosController : ControllerBase
    {

        //private readonly IClientesContactossService _ClientesContactossService;

        private readonly YucodeDevelopmentJNC_AQContext _db;
        private readonly ClientesContactosService _clienteContactoService;

        public ClientesContactosController(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
            _clienteContactoService = new ClientesContactosService(db);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var contactos = _clienteContactoService.GetAll();
            return Ok(contactos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)

        {
            var contactos = _clienteContactoService.GetById(id);
            return Ok(contactos);
        }

        [HttpGet("historico/{id}")]
        public async Task<IActionResult> GetHistoricoById(int id)

        {
            var contactos = _clienteContactoService.GetHistoricoById(id);
            return Ok(contactos);
        }


        [HttpPost]
        public async Task<IActionResult> Insert(ClientesContactos clientesContactos)
        {
            //var cliente = _mapper.Map<ClientesContactos>(ClientesContactos);

            //await _ClientesContactossService.Add(cliente);

            //ClientesContactos = _mapper.Map<ClientesContactos>(cliente);
            clientesContactos.Id = 0;
            _db.Add(clientesContactos);
            _db.SaveChanges();
            var response = new ApiResponses<bool>(true);
            return Ok(response);
        }

        [HttpPut]
        public void Update(int id, ClientesContactos ClientesContactos)
        {
            //var cliente = _mapper.Map<ClientesContactos>(ClientesContactos);

            //_ClientesContactossService.Update(cliente);

        }

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {

            //await _ClientesContactossService.Delete(id);

        }

        [HttpGet("codigo/{codigo}")]
        public IActionResult GetByCodigoCliente(int codigo)
        {
            //var cliente = _ClientesContactossService.GetByCodigoCliente(codigo);
            //var ClientesContactos = _mapper.Map<IEnumerable<ClientesContactos>>(cliente);
            //var response = new ApiResponses<IEnumerable<ClientesContactos>>(ClientesContactos);
            return Ok(false);
        }

        [HttpPost("actualizarContactos/{idCliente}/{idUsuarioLoged}")]
        public IActionResult ActualizarContactos(List<ClientesContactos> contactos, int idCliente, int idUsuarioLoged)
        {
            try
            {
                DateTime fechaUpdate = DateTime.Now;
                var contactosViejos = (from logs in _db.ClientesContactos where idCliente == logs.IdCliente select logs).ToList();
                //var contactosModificados = _mapper.Map<IEnumerable<ClientesContactos>>(contactos);

                if (contactos.Count() == 0)
                {
                    foreach (var contacto in contactosViejos)
                    {
                        var contactoHistorico = ComparadorContactos.CrearContactoHistorico(contacto);
                        contactoHistorico.FechaBajaRegistro = fechaUpdate;
                        contactoHistorico.AddIdUser = idUsuarioLoged;
                        _db.Remove(contacto);
                        _db.Add(contactoHistorico);
                    }
                    _db.SaveChanges();
                    return Ok(true);
                }
                foreach (var contacto in contactos)
                {
                    //Si el id es menor que 0 quiere decir que se ha creado desde el front
                    if (contacto.Id < 0)
                    {
                        //Se pone a cero porque es autogenerado
                        contacto.Id = 0;
                        contacto.IdCliente = idCliente;
                        contacto.FechaAltaRegistro = fechaUpdate;
                        contacto.AddIdUser = idUsuarioLoged;
                        _db.Add(contacto);
                        continue;
                    }
                    var contactoViejo = (from log in contactosViejos where log.Id == contacto.Id select log).FirstOrDefault();
                    //Si son diferentes, añadimos el contacto al histórico y modificamos el contacto
                    if (ComparadorContactos.CompararContactos(contactoViejo, contacto) == false)
                    {
                        var contactoHistorico = ComparadorContactos.CrearContactoHistorico(contactoViejo);
                        contactoHistorico.FechaBajaRegistro = fechaUpdate;
                        contactoHistorico.AddIdUser = idUsuarioLoged;
                        _db.Add(contactoHistorico);
                        ComparadorContactos.ModificarContactoViejo(ref contactoViejo, contacto);
                        contactoViejo.FechaAltaRegistro = fechaUpdate;
                        contactoViejo.AddIdUser = idUsuarioLoged;
                        _db.Update(contactoViejo);
                        continue;
                    }
                }

                foreach (var contacto in contactosViejos)
                {
                    var existeContacto = (from log in contactos where log.Id == contacto.Id select log).FirstOrDefault();
                    //Si no existe el contacto viejo en la lista de los nuevos, lo borramos porque lo han borrado desde el front
                    if (existeContacto == null)
                    {
                        var historico = ComparadorContactos.CrearContactoHistorico(contacto);
                        historico.AddIdUser = idUsuarioLoged;
                        historico.FechaBajaRegistro = fechaUpdate;
                        _db.Add(historico);
                        _db.Remove(contacto);
                    }
                }
                _db.SaveChanges();
                //var contactosBorrar = contactosViejos.Where(c => c)

                //var cliente = _clientesContactosService.GetByCodigoCliente(codigo);
                //var ClientesContactosDTO = _mapper.Map<IEnumerable<ClientesContactos>>(cliente);
                //var response = new ApiResponses<IEnumerable<ClientesContactos>>(ClientesContactosDTO);
            }
            catch (Exception ex)
            {
                return Ok(false);
            }
            return Ok(true);
        }

        [HttpGet("GeUltimoUsuarioModificacionContactos/{idCliente}")]
        public IActionResult GeUltimoUsuarioModificacionContactos(int idCliente)
        {
            //var result = _userService.GetUsuarios();
            var x = _clienteContactoService.GeUltimoUsuarioModificacion(idCliente);
            return Ok(x);
        }
    }
}
