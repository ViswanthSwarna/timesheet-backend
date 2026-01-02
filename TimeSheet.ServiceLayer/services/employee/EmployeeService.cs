using AutoMapper;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.models.employee;

namespace TimeSheet.ServiceLayer.services.employee
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public EmployeeService(IUserRepository userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }
        public async Task<List<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            var employees =await _userRepo.GetAllEmployeesAsync();
            return _mapper.Map<List<EmployeeResponseDto>>(employees);
        }
    }
}
