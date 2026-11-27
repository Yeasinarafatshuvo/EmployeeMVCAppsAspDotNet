using EmployeeCrudApps.Common;
using EmployeeCrudApps.Data;
using EmployeeCrudApps.Models;
using EmployeeCrudApps.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace EmployeeCrudApps.Services;

public class EmployeeService : IEmployeeService
{
    private const string DepartmentsCacheKey = "EmployeeCrudApps.Departments.All";
    private const int MaxPageSize = 100;

    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(
        AppDbContext db,
        IMemoryCache cache,
        ILogger<EmployeeService> logger)
    {
        _db = db;
        _cache = cache;
        _logger = logger;
    }

    public async Task<EmployeeListViewModel> GetPagedAsync(
        string? search,
        int? departmentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _db.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(e => e.FullName.Contains(search)
                                  || e.Email.Contains(search)
                                  || e.Phone.Contains(search));
        }

        if (departmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == departmentId.Value);
        }

        var total = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        if (totalPages > 0 && page > totalPages)
        {
            page = totalPages;
        }

        List<EmployeeListItemViewModel> items = [];

        if (total > 0)
        {
            items = await query
                .OrderByDescending(e => e.CreatedAt)
                .ThenByDescending(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeListItemViewModel
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Email = e.Email,
                    DepartmentName = e.Department!.Name,
                    Salary = e.Salary,
                    IsActive = e.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        var departments = await GetDepartmentsAsync(cancellationToken);
        var result = new EmployeeListViewModel
        {
            Items = items,
            Search = search,
            DepartmentId = departmentId,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
        result.PopulateDepartments(departments);

        return result;
    }

    public Task<EmployeeDetailsViewModel?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken = default) =>
        _db.Employees.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EmployeeDetailsViewModel
            {
                Id = e.Id,
                FullName = e.FullName,
                Email = e.Email,
                Phone = e.Phone,
                Age = e.Age,
                Salary = e.Salary,
                JoinDate = e.JoinDate,
                Gender = e.Gender,
                DepartmentName = e.Department!.Name,
                Address = e.Address,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

    public Task<EmployeeFormViewModel?> GetFormAsync(
        int id,
        CancellationToken cancellationToken = default) =>
        _db.Employees.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EmployeeFormViewModel
            {
                Id = e.Id,
                FullName = e.FullName,
                Email = e.Email,
                Phone = e.Phone,
                Age = e.Age,
                Salary = e.Salary,
                JoinDate = e.JoinDate,
                Gender = e.Gender,
                DepartmentId = e.DepartmentId,
                Address = e.Address,
                IsActive = e.IsActive
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ServiceResult> CreateAsync(
        EmployeeFormViewModel vm,
        CancellationToken cancellationToken = default)
    {
        var validationError = await ValidateReferencesAsync(vm, excludeId: null, cancellationToken);
        if (validationError is not null)
        {
            return validationError;
        }

        var entity = new Employee();
        MapToEntity(vm, entity);

        _db.Employees.Add(entity);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Employee created. Id={Id}", entity.Id);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Database constraint violation while creating employee with Email={Email}", vm.Email);
            return ServiceResult.ValidationError(nameof(vm.Email), "Unable to save employee. The email may already be in use or the selected department is invalid.");
        }
    }

    public async Task<ServiceResult> UpdateAsync(
        EmployeeFormViewModel vm,
        CancellationToken cancellationToken = default)
    {
        var entity = await _db.Employees.FindAsync([vm.Id], cancellationToken);
        if (entity is null)
        {
            return ServiceResult.NotFound();
        }

        var validationError = await ValidateReferencesAsync(vm, excludeId: vm.Id, cancellationToken);
        if (validationError is not null)
        {
            return validationError;
        }

        MapToEntity(vm, entity);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Employee updated. Id={Id}", entity.Id);
            return ServiceResult.Success();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency conflict while updating Employee Id={Id}", vm.Id);
            return ServiceResult.Failure("This employee record was modified or deleted by another user. Please reload and try again.");
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Database constraint violation while updating Employee Id={Id}", vm.Id);
            return ServiceResult.ValidationError(nameof(vm.Email), "Unable to update employee. The email may already be in use or the selected department is invalid.");
        }
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _db.Employees.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _db.Employees.Remove(entity);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogWarning("Employee deleted. Id={Id}", id);
            return true;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency issue while deleting Employee Id={Id}", id);
            return false;
        }
    }

    public Task<bool> EmailExistsAsync(
        string email,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Task.FromResult(false);
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();
        return _db.Employees.AsNoTracking().AnyAsync(
            e => e.Email == normalizedEmail && (excludeId == null || e.Id != excludeId),
            cancellationToken);
    }

    public async Task<IReadOnlyList<DepartmentOptionViewModel>> GetDepartmentsAsync(
        CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(DepartmentsCacheKey, out IReadOnlyList<DepartmentOptionViewModel>? cached)
            && cached is not null)
        {
            return cached;
        }

        var departments = await _db.Departments.AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentOptionViewModel(d.Id, d.Name))
            .ToListAsync(cancellationToken);

        _cache.Set(
            DepartmentsCacheKey,
            departments,
            new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            });

        return departments;
    }

    private async Task<ServiceResult?> ValidateReferencesAsync(
        EmployeeFormViewModel vm,
        int? excludeId,
        CancellationToken cancellationToken)
    {
        if (!vm.DepartmentId.HasValue || !await DepartmentExistsAsync(vm.DepartmentId.Value, cancellationToken))
        {
            return ServiceResult.ValidationError(nameof(vm.DepartmentId), "Selected department does not exist.");
        }

        if (await EmailExistsAsync(vm.Email, excludeId, cancellationToken))
        {
            return ServiceResult.ValidationError(nameof(vm.Email), "This email is already in use.");
        }

        return null;
    }

    private async Task<bool> DepartmentExistsAsync(int departmentId, CancellationToken cancellationToken)
    {
        var departments = await GetDepartmentsAsync(cancellationToken);
        return departments.Any(d => d.Id == departmentId);
    }

    private static void MapToEntity(EmployeeFormViewModel vm, Employee e)
    {
        e.FullName = vm.FullName.Trim();
        e.Email = vm.Email.Trim().ToLowerInvariant();
        e.Phone = vm.Phone.Trim();
        e.Age = vm.Age!.Value;
        e.Salary = vm.Salary!.Value;
        e.JoinDate = vm.JoinDate!.Value.Date;
        e.Gender = vm.Gender!.Value;
        e.DepartmentId = vm.DepartmentId!.Value;
        e.Address = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim();
        e.IsActive = vm.IsActive;
    }
}