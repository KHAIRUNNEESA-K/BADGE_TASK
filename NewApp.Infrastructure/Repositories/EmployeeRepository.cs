using Microsoft.EntityFrameworkCore;
using NewApp.Core.Entities;
using NewApp.Core.Interface;
using NewApp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewApp.Infrastructure.Repositories
{
    public class EmployeeRepository(AppDbContext dbContext) : IEmployeeRepository
    {
         public async Task<EmployeeEntity> AddEmployeeAsync(EmployeeEntity entity)
        {
            entity.Id=Guid.NewGuid();
            dbContext.Employee.Add(entity);
            await dbContext.SaveChangesAsync();
            return entity;
        }
        public async Task<IEnumerable<EmployeeEntity>> GetEmployees()
        {
            return await dbContext.Employee.ToListAsync();
        }
    }
}
