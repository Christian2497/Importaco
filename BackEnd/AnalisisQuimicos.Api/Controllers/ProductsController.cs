using AnalisisQuimicos.Core.Entities;
using AnalisisQuimicos.Core.QueryFilters;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AnalisisQuimicos.Core.Interfaces;
using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Services;
using System.ServiceProcess;
using System;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace AnalisisQuimicos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly YucodeDevelopmentJNC_AQContext _db;
        private readonly ProductsService _productsService;

        public ProductsController(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
            _productsService = new ProductsService(db);
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var result = _productsService.GetProducts();
            return Ok(result);
        }
    }
}
