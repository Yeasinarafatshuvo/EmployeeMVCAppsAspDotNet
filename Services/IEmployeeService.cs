using EmployeeCrudApps.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeCrudApps.Services;

public interface IEmployeeService
{
    Task<EmployeeListViewModel> GetPagedAsync(string? search, int? departmentId, int page, int pageSize);
    Task<EmployeeDetailsViewModel?> GetDetailsAsync(int id);
    Task<EmployeeFormViewModel?> GetFormAsync(int id);
    Task CreateAsync(EmployeeFormViewModel vm);
    Task<bool> UpdateAsync(EmployeeFormViewModel vm);
    Task<bool> DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    Task<List<SelectListItem>> GetDepartmentsAsync();
}