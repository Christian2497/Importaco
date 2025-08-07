using AnalisisQuimicos.Api.Responses;
using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Entities;
using AnalisisQuimicos.Core.QueryFilters;
using AnalisisQuimicos.Core.Services;
using AnalisisQuimicos.Infrastructure.Interfaces;
using AnalisisQuimicos.Infrastructure.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnalisisQuimicos.Api.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        UsuarioService _userService;
        private readonly IPasswordService _passwordService;
        public readonly YucodeDevelopmentJNC_AQContext _db;
        public UsuarioController(YucodeDevelopmentJNC_AQContext db, IPasswordService passwordService) 
        {
            _db = db;
            _userService = new UsuarioService(db);
            _passwordService = passwordService;
        }

        [HttpGet]
        public IActionResult GetUsuarios([FromQuery]UsuariosQueryFilter filtro)
        {
            //var result = _userService.GetUsuarios();
            //var result = (from logs in _db.Usuarios select logs).ToList();
            var result = _userService.GetUsuarios();
            return Ok(result);
        }

        [HttpGet ("{id}")]
        public async Task<IActionResult> GetUsuario(int id)
        
        {
            return Ok(true);
        }

        [HttpGet("getHistorico")]
        public async Task<IActionResult> GetHistorico(int idUsuario)
        {
            var resultado = _userService.getHistorico(idUsuario);
            return Ok(resultado);
        }

        [HttpGet("getHistoricoSesiones")]
        public async Task<IActionResult> GetHistoricoSesiones(int idUsuario)
        {
            var resultado = _userService.getHistoricoSesiones(idUsuario);
            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> PostUsuario(int idUsuarioLoged, Usuarios usuario)
        {
            usuario.Password = _passwordService.Hash(usuario.Password);
            var result = _userService.InsertUsuario(usuario, idUsuarioLoged);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> PutUsuario(int idUsuarioLoged, Usuarios usuario)
        {
            var result = _userService.UpdateUsuario(usuario, idUsuarioLoged);
            return Ok(result);
        }
         
        [HttpDelete ("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
         {
            return Ok(true);
        }
    }
}
