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
    public class LogsbbddsController : ControllerBase
	{
		private readonly YucodeDevelopmentJNC_AQContext _db;
		private readonly LogsbbddsService _logsService;
        private readonly string serviceName = "Macsa-Importaco-SAP";

        public LogsbbddsController(YucodeDevelopmentJNC_AQContext db)
		{
			_db = db;
			_logsService = new LogsbbddsService(db);
		}

		[HttpGet]
		public IActionResult GetLogs()
		{
			//var result = _userService.GetUsuarios();
			//var result = (from logs in _db.Usuarios select logs).ToList();
			var result = _logsService.GetLogs();
			return Ok(result);
		}

        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetLog(int id)

        //{
        //	return Ok(true);
        //}

        [HttpGet("status")]
        public IActionResult GetServiceStatus()
        {
            try
            {
                bool isRunning = ExecuteCommand($"sc query \"{serviceName}\" | find \"RUNNING\"");
                return Ok(new { Service = serviceName, Status = isRunning ? "Running" : "Stopped" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error al comprobar el estado del servicio", Error = ex.Message });
            }
        }

        [HttpPost("stop")]
        public IActionResult StopService()
        {
            try
            {
                bool stopped = ExecuteCommand($"net stop \"{serviceName}\"");
                if (stopped)
                    return Ok(new { Service = serviceName, Message = "Servicio detenido correctamente" });
                else
                    return StatusCode(500, new { Service = serviceName, Message = "No se pudo detener el servicio" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error al detener el servicio", Error = ex.Message });
            }
        }

        [HttpPost("start")]
        public IActionResult StartService()
        {
            try
            {
                bool started = ExecuteCommand($"net start \"{serviceName}\"");
                if (started)
                    return Ok(new { Service = serviceName, Message = "Servicio iniciado correctamente" });
                else
                    return StatusCode(500, new { Service = serviceName, Message = "No se pudo iniciar el servicio" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error al iniciar el servicio", Error = ex.Message });
            }
        }

        private bool ExecuteCommand(string command)
        {
            using (Process process = new Process())
            {
                process.StartInfo.FileName = "cmd.exe";
                process.StartInfo.Arguments = $"/c {command}";
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();
                process.WaitForExit();

                return process.ExitCode == 0;
            }
        }


    }
}
