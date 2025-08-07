using System;
using System.Collections.Generic;

namespace AnalisisQuimicos.Core.Entities
{
	public class Logsbbdds
	{
		public int Id { get; set; }
		public string Linea { get; set; }
		public string Dispositivo { get; set; }
		public string Producto { get; set; }
		public string Lote { get; set; }
		public int Cantidad { get; set; }
		public string SSCC { get; set; } //USUARIO
		public DateTime FechaHoraLog { get; set; }
		public string Modo { get; set; }
		public string Tipo { get; set; }
		public string Mensaje { get; set; }
		public string Logger { get; set; }
		public string Exception { get; set; }

	}
}
