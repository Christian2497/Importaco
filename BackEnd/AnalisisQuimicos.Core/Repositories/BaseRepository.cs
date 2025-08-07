using AnalisisQuimicos.Core.Data;
using AnalisisQuimicos.Core.Entities;

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalisisQuimicos.Infrastructure.Repositories
{
    public class BaseRepository<T>  : BaseEntity
    {

        private readonly YucodeDevelopmentJNC_AQContext _context;

        public BaseRepository(YucodeDevelopmentJNC_AQContext context)
        {
            _context = context;
        }
    }
}
