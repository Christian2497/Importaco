using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Entities
{
    public partial class ClientesContactosHistorico : BaseEntity
    {
        public int? IdCliente { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Extension { get; set; }
        public string Telefono1 { get; set; }
        public string Direccion { get; set; }
        public string Cargo { get; set; }
        public string Email { get; set; }
        public bool? ContactoPrincipal { get; set; }
        public DateTime? FechaAltaRegistro { get; set; }
        public DateTime? FechaBajaRegistro { get; set; }
        public string Comentarios { get; set; }
    }
}
