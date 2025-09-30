using Microsoft.EntityFrameworkCore;
using NewApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewApp.Infrastructure.Data
{
    public  class AppDbContext (DbContextOptions<AppDbContext> options): DbContext(options)
    {
        public DbSet<EmployeeEntity> Employee { get; set; }
    }

}

