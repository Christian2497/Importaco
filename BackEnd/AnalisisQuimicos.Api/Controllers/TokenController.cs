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

namespace AnalisisQuimicos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly UsuarioService _usuarioService;
        private readonly IOptions<PasswordOptions> _options;
        private readonly PasswordService _passwordService;
        private YucodeDevelopmentJNC_AQContext _db;
        //private readonly IPasswordService _passwordService;
        public TokenController(IConfiguration configuration, YucodeDevelopmentJNC_AQContext db, IOptions<PasswordOptions> options)
        {
            _configuration = configuration;
            _db = db;
            _passwordService = new PasswordService(options);
            _usuarioService = new UsuarioService(db);
            //_passwordService = passwordService;
        }

        [HttpPost]
        public async Task<IActionResult> Authentication(UserLogin login)
        {
            //si es un usuario valido
            var validation = await IsValidUser(login);
            if (validation.Item1)
            {
                var token = GenerateToken(validation.Item2);
                return Ok(new { token, validation.Item2 });
            }

            return Ok(false);
        }

        [HttpPost("testToken")]
        public async Task<IActionResult> TestToken(string name, string pass)
        {
            //si es un usuario valido
            //var validation = await IsValidUser(login);
            //if (validation.Item1)
            //{
            //var token = GenerateToken(validation.Item2);
            //return Ok(new { token, validation.Item2 });
            //}
            var usuario = new Usuarios()
            {
                Nombre = name,
                Password = pass,
                Usuario = "test",
                IdPerfil = 1
            };
            var token = GenerateToken(usuario);

            return Ok(token);
        }

        [HttpPost("sinProteccion")]
        public async Task<IActionResult> SinProteccion(string name, string pass)
        {
            //si es un usuario valido
            //var validation = await IsValidUser(login);
            //if (validation.Item1)
            //{
            //var token = GenerateToken(validation.Item2);
            //return Ok(new { token, validation.Item2 });
            //}

            return Ok("Entro en sin proteccion");
        }
        [Authorize]
        [HttpPost("conProteccion")]
        public async Task<IActionResult> ConProteccion(string name, string pass)
        {
            //si es un usuario valido
            //var validation = await IsValidUser(login);
            //if (validation.Item1)
            //{
            //var token = GenerateToken(validation.Item2);
            //return Ok(new { token, validation.Item2 });
            //}

            return Ok("Entro en con proteccion");
        }

        private async Task<(bool, Usuarios)> IsValidUser(UserLogin login)
        {
            var user = await _usuarioService.GetLoginByCredentials(login);
            var isValid = _passwordService.Check(user.Password, login.Password);
            //var isValid = true;
            return (isValid, user);
        }

        private string GenerateToken(Usuarios usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var byteKey = Encoding.UTF8.GetBytes(_configuration["Authentication:SecretKey"]);

            var tokenDes = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, usuario.Nombre),
                    new Claim("User", usuario.Usuario),
                    new Claim(ClaimTypes.Role, usuario.IdPerfil.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(byteKey), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDes);

            return tokenHandler.WriteToken(token);

            ////Header
            //var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:SecretKey"]));
            //var singingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            //var header = new JwtHeader(singingCredentials);

            ////Claims
            //var claims = new[]
            //{
            //    new Claim(ClaimTypes.Name, usuario.Nombre),
            //    new Claim("User", usuario.Usuario),
            //    new Claim(ClaimTypes.Role, usuario.IdPerfil.ToString()),
            //};

            ////Payload
            //var payload = new JwtPayload
            //(

            //    _configuration["Authentication:Issuer"],
            //    _configuration["Authentication:Audience"],
            //    claims,
            //    DateTime.UtcNow, //Lo he cambiado porque me daba este error (idx12401 expires ' pii is hidden)
            //    DateTime.UtcNow.AddMinutes(10)

            //);

            //var token = new JwtSecurityToken(header, payload);

            //return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
