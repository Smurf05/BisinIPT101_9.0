using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bisin.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bisin.Framework.Interfaces
{
    public interface IMotorcycleRepository : IRepository<Motorcycle>
    {
        Task<IEnumerable<Motorcycle>> SearchAsync(string? query);
    }
}
