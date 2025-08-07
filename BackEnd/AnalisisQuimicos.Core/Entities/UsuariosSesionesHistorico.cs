using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Entities
{
    public class UsuariosSesionesHistorico :BaseEntity
    {
        public int? IdUsuario { get; set; }
        public DateTime? FechaLogin { get; set; }
        public DateTime? FechaLogout { get; set; }
        public string Navegador { get; set; }
        public string SistemaOperativo { get; set; }
        public string Dispositivo { get; set; }
        public string MotivoLogout { get; set; }
    }
}
