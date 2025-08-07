using AnalisisQuimicos.Core.Entities;
using AnalisisQuimicos.Core.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AnalisisQuimicos.Core.Interfaces;
using AnalisisQuimicos.Core.Exceptions;
using AnalisisQuimicos.Core.Utilidades;

namespace AnalisisQuimicos.Core.Services
{
	public class LogsbbddsService
	{
        private readonly YucodeDevelopmentJNC_AQContext _db;
        public LogsbbddsService(YucodeDevelopmentJNC_AQContext db)
		{
			_db = db;
		}

		public List<Logsbbdds> GetLogs()
		{
            return (from log in _db.Logsbbdds select log).Take(100).ToList();
        }

		//public async Task<Usuarios> GetLogs(int id)
		//{
		//	return null;
		//}
	

	}
}
