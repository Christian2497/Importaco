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
    public class LineDescriptionsController : ControllerBase
    {
        private readonly YucodeDevelopmentJNC_AQContext _db;
        private readonly LineDescriptionsService _lineDescriptionsService;

        public LineDescriptionsController(YucodeDevelopmentJNC_AQContext db)
        {
            _db = db;
            _lineDescriptionsService = new LineDescriptionsService(db);
        }

        [HttpGet]
        public IActionResult GetLineDescriptions()
        {
            var result = _lineDescriptionsService.GetLineDescriptions();
            return Ok(result);
        }
    }
}
