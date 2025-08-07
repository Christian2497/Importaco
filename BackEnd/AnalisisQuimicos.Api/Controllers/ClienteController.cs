using AnalisisQuimicos.Api.Responses;
using AnalisisQuimicos.Core.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Services;

namespace AnalisisQuimicos.Api.Controllers
{

    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly YucodeDevelopmentJNC_AQContext _db;
        private readonly ClienteService _clienteService;

        public ClienteController(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
            _clienteService = new ClienteService(db);
        }

        [HttpGet]
        public IActionResult GetClientes()
        {
            //var result = _userService.GetUsuarios();
            var x = _clienteService.GetAll();
            return Ok(x);
        }
        [HttpGet("GetHistoricoCliente/{idCliente}")]
        public IActionResult GetHistoricoCliente(int idCliente)
        {
            //var result = _userService.GetUsuarios();
            var x = _clienteService.GetHistoricoCliente(idCliente);
            return Ok(x);
        }

        [HttpGet("GeUltimoUsuarioModificacion/{idCliente}")]
        public IActionResult GeUltimoUsuarioModificacion(int idCliente)
        {
            //var result = _userService.GetUsuarios();
            var x = _clienteService.GeUltimoUsuarioModificacion(idCliente);
            return Ok(x);
        }

        [HttpPost("{idUsuarioLoged}")]
        public IActionResult Insert(Clientes cliente, int idUsuarioLoged)
        {
            var clienteInsertado = _clienteService.Insert(cliente, idUsuarioLoged);
            return Ok(clienteInsertado);
        }

        [HttpPut("update/{idUsuarioLoged}")]
        public async Task UpdateAsync(Clientes cliente, int idUsuarioLoged)
        {
            try
            {
                _clienteService.Update(cliente, idUsuarioLoged);
            }
            catch(Exception ex)
            {

            }

        }
        [HttpDelete("{id}/{idUsuarioLoged}")]
        public async Task Delete(int id, int idUsuarioLoged)
        {
            _clienteService.Delete(id, idUsuarioLoged);

        }
    }
}
