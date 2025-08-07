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
    public class PrintedProductsController : ControllerBase
    {
        private readonly YucodeDevelopmentJNC_AQContext _db;
        private readonly PrintedProductsService _printedProductsService;

        public PrintedProductsController(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
            _printedProductsService = new PrintedProductsService(db);
        }

        [HttpGet]
        public IActionResult GetPrintedProducts()
        {
            var result = _printedProductsService.GetPrintedProducts();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetPrintedProductsById(int id)
        {
            var result = _printedProductsService.GetPrintedProductsByLineDescriptionId(id);
            return Ok(result);
        }
    }
}
