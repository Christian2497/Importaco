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
using Microsoft.EntityFrameworkCore;

namespace AnalisisQuimicos.Core.Services
{
	public class ProductsService
	{
		private readonly YucodeDevelopmentJNC_AQContext _db;
		public ProductsService(YucodeDevelopmentJNC_AQContext db)
		{
			_db = db;
		}

		public List<Products> GetProducts()
		{
			return (from prod in _db.Products select prod).ToList();
		}

		//public async Task<Usuarios> GetLogs(int id)
		//{
		//	return null;
		//}


	}
}
