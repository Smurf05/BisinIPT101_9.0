using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bisin.Framework.Data.DesignTime
{
    public class BisinDbContextFactory : IDesignTimeDbContextFactory<BisinDbContext>
    {
        public BisinDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BisinDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=.;Database=BisinDb;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new BisinDbContext(optionsBuilder.Options);
        }
    }
}
