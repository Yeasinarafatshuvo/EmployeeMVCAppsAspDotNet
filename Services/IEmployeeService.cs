using EmployeeCrudApps.Common;
using EmployeeCrudApps.ViewModels;

namespace EmployeeCrudApps.Services;

public interface IEmployeeService
{
    Task<EmployeeListViewModel> GetPagedAsync(
        string? search,
        int? departmentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<EmployeeDetailsViewModel?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<EmployeeFormViewModel?> GetFormAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ServiceResult> CreateAsync(
        EmployeeFormViewModel vm,
        CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateAsync(
        EmployeeFormViewModel vm,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(
        string email,
        int? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DepartmentOptionViewModel>> GetDepartmentsAsync(
        CancellationToken cancellationToken = default);
}