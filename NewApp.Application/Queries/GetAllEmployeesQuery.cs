using MediatR;
using NewApp.Core.Entities;
using NewApp.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewApp.Application.Queries
{
    public record GetAllEmployeesQuery() : IRequest<IEnumerable<EmployeeEntity>>;
    public class GetAllEmployeeQueryHandler(IEmployeeRepository employeeRepository)
        :IRequestHandler<GetAllEmployeesQuery, IEnumerable<EmployeeEntity>>
    {
        public async Task<IEnumerable<EmployeeEntity>> Handle(GetAllEmployeesQuery request,CancellationToken cancellationToken)
        {
            return await employeeRepository.GetEmployees();
        }
    }
}
