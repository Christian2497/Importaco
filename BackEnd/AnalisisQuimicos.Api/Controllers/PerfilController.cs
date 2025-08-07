using AnalisisQuimicos.Api.Responses;
using AnalisisQuimicos.Core.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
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
    public class PerfilController : ControllerBase
    {
        private readonly IMapper _mapper;


        public PerfilController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            
            return Ok(true);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(true);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(Perfiles clienteDto)
        {
            return Ok(true);
        }

        [HttpPut]
        public void Update(int id, Perfiles clienteDto)
        {
        }

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
        }
    }
}
