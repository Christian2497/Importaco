using System;
using System.Collections.Generic;

namespace AnalisisQuimicos.Core.Entities
{
    public partial class Usuarios : BaseEntity, ICloneable
    {
        public int? IdPerfil { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string Usuario { get; set; }
        public string Password { get; set; }
        public bool? Activo { get; set; }
        public int? Firma { get; set; }
        public int? SesionesPermitidas { get; set; }
        public int? SesionesAbiertas { get; set; }
        public DateTime? FechaAltaRegistro { get; set; }
        public DateTime? FechaBajaRegistro { get; set; }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
