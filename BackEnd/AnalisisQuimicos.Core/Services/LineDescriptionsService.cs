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
	public class LineDescriptionsService
	{
		private readonly YucodeDevelopmentJNC_AQContext _db;
		public LineDescriptionsService(YucodeDevelopmentJNC_AQContext db)
		{
			_db = db;
		}

		public List<LineDescriptions> GetLineDescriptions()
		{
			return (from ld in _db.LineDescriptions select ld).ToList();
		}

		//public async Task<Usuarios> GetLogs(int id)
		//{
		//	return null;
		//}


	}
}
