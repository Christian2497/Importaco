using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalisisQuimicos.Infrastructure.Repositories
{
    public class ClientesContactosRepository : BaseRepository<ClientesContactos>
    {
        public ClientesContactosRepository(YucodeDevelopmentJNC_AQContext context) : base(context) { }

    }
}
