using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnalisisQuimicos.Infrastructure.Repositories
{
    public class UsuarioRepository : BaseRepository<Usuarios>
    {
        public UsuarioRepository(YucodeDevelopmentJNC_AQContext context ) : base(context) { }

        public async Task<Usuarios> GetLoginByCredentials(UserLogin userLogin)
        {
            return null;
        }

        public async Task<Usuarios> GetUsuariosByClient(int idClient)
        {
            return null;
        }

        public async Task<IEnumerable<Usuarios>> GetUsuariosByPerfil(int idPerfil)
        {
            return null;
        }
    }
}
