using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.models.employee;

namespace TimeSheet.ServiceLayer.services.employee
{
    public interface IEmployeeService
    {
        Task<List<EmployeeResponseDto>> GetAllEmployeesAsync();
    }
}
