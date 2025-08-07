using AnalisisQuimicos.Core.Entities;
using AnalisisQuimicos.Core.QueryFilters;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnalisisQuimicos.Core.Interfaces
{
    public interface IUsuarioService
    {
        Task<Usuarios> GetUsuario(int id);

        Task InsertUsuario(Usuarios usuario, int idUsuarioLoged);

        Task<bool> DeleteUsuario(int id, int idUsuarioLoged);

        Task<bool> UpdateUsuario(Usuarios usuario, int idUsuarioLoged);

        Task<Usuarios> GetLoginByCredentials(UserLogin userLogin);

        Task RegisterUser(Usuarios usuario);
    }
}