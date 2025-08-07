using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Entities;
using AnalisisQuimicos.Core.Interfaces;
using AnalisisQuimicos.Core.Services;
using AnalisisQuimicos.Infrastructure.Interfaces;
using AnalisisQuimicos.Infrastructure.Options;
using AnalisisQuimicos.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AnalisisQuimicos.Core.Models;

namespace AnalisisQuimicos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosSesionesHistoricoController : ControllerBase
    {
        private readonly UsuariosSesionesHistoricoService _usuariosSesionesService;
        public UsuariosSesionesHistoricoController(YucodeDevelopmentJNC_AQContext db)
        {
            _usuariosSesionesService = new UsuariosSesionesHistoricoService(db);
        }

        [HttpGet("getHistoricoPorIdUsuario")]
        public async Task<IActionResult> GetHistoricoPorIdUsuario(int idUsuario)
        {
            var historico = _usuariosSesionesService.GetHistoricoPorIdUsuario(idUsuario);
            return Ok(historico);
        }

        [HttpPost("crearLogin")]
        public async Task<IActionResult> CrearLogin(DatosLogin datosLogin)
        {
            var resultado = _usuariosSesionesService.CrearRegistroSesion(datosLogin);
            return Ok(resultado);
        }

        [HttpPost("cerrarLogin")]
        public async Task<IActionResult> CerrarLogin(int idLogin, string motivo)
        {
            var actualizadoCorrectamente = _usuariosSesionesService.FinalizarRegistroSesion(idLogin, motivo);
            return Ok(actualizadoCorrectamente);
        }
    }
}
