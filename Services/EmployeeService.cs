using EmployeeCrudApps.Data;
using EmployeeCrudApps.Models;
using EmployeeCrudApps.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeCrudApps.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(AppDbContext db, ILogger<EmployeeService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<EmployeeListViewModel> GetPagedAsync(
        string? search, int? departmentId, int page, int pageSize)
    {
        var query = _db.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(e => e.FullName.Contains(search)
                                  || e.Email.Contains(search)
                                  || e.Phone.Contains(search));
        }

        if (departmentId.HasValue)
            query = query.Where(e => e.DepartmentId == departmentId.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EmployeeListItemViewModel      // Projection: শুধু দরকারি কলাম
            {
                Id = e.Id,
                FullName = e.FullName,
                Email = e.Email,
                DepartmentName = e.Department!.Name,
                Salary = e.Salary,
                IsActive = e.IsActive
            })
            .ToListAsync();

        return new EmployeeListViewModel
        {
            Items = items,
            Search = search,
            DepartmentId = departmentId,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Departments = await GetDepartmentsAsync()
        };
    }

    public Task<EmployeeDetailsViewModel?> GetDetailsAsync(int id) =>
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
            .FirstOrDefaultAsync();

    public Task<EmployeeFormViewModel?> GetFormAsync(int id) =>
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
            .FirstOrDefaultAsync();

    public async Task CreateAsync(EmployeeFormViewModel vm)
    {
        var entity = new Employee();
        MapToEntity(vm, entity);

        _db.Employees.Add(entity);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Employee created. Id={Id}", entity.Id);
    }

    public async Task<bool> UpdateAsync(EmployeeFormViewModel vm)
    {
        var entity = await _db.Employees.FindAsync(vm.Id);
        if (entity is null) return false;

        MapToEntity(vm, entity);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Employee updated. Id={Id}", entity.Id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Employees.FindAsync(id);
        if (entity is null) return false;

        _db.Employees.Remove(entity);
        await _db.SaveChangesAsync();

        _logger.LogWarning("Employee deleted. Id={Id}", id);
        return true;
    }

    public Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        email = email.Trim().ToLowerInvariant();
        return _db.Employees.AnyAsync(e => e.Email == email
                                        && (excludeId == null || e.Id != excludeId));
    }

    public async Task<List<SelectListItem>> GetDepartmentsAsync() =>
        await _db.Departments.AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new SelectListItem(d.Name, d.Id.ToString()))
            .ToListAsync();

    // Create ও Update দুটোর জন্য একই ম্যাপিং (DRY)
    private static void MapToEntity(EmployeeFormViewModel vm, Employee e)
    {
        e.FullName = vm.FullName.Trim();
        e.Email = vm.Email.Trim().ToLowerInvariant();
        e.Phone = vm.Phone.Trim();
        e.Age = vm.Age!.Value;
        e.Salary = vm.Salary!.Value;
        e.JoinDate = vm.JoinDate!.Value;
        e.Gender = vm.Gender!.Value;
        e.DepartmentId = vm.DepartmentId!.Value;
        e.Address = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim();
        e.IsActive = vm.IsActive;
    }
}