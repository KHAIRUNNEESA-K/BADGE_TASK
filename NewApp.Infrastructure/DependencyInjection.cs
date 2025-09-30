using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NewApp.Core.Interface;
using NewApp.Infrastructure.Data;
using NewApp.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewApp.Infrastructure
{
        public static class DependencyInjection
        {
            public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
            {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer("Server= LENOVO\\MSSQLSERVER02; Database= NewAppDb; Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true");
            });
            services.AddScoped<IEmployeeRepository,EmployeeRepository>();
                return services;
            }
        }

}
