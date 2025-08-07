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
	public class PrintedProductsService
	{
		private readonly YucodeDevelopmentJNC_AQContext _db;
		public PrintedProductsService(YucodeDevelopmentJNC_AQContext db)
		{
			_db = db;
		}

		public List<PrintedProducts> GetPrintedProducts()
		{
			return (from print in _db.PrintedProducts select print).ToList();
		}

		public List<PrintedProducts> GetPrintedProductsByLineDescriptionId(int lineDescriptionId)
		{
			return _db.PrintedProducts
					  .Where(p => p.LineDescriptionId == lineDescriptionId)
					  .ToList();
		}


	}
}
