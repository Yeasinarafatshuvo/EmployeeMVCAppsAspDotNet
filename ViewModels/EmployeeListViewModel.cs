using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeCrudApps.ViewModels;

public class EmployeeListViewModel
{
    public List<EmployeeListItemViewModel> Items { get; set; } = [];
    public string? Search { get; set; }
    public int? DepartmentId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
    public IEnumerable<SelectListItem> Departments { get; set; } = [];

    public void PopulateDepartments(IEnumerable<DepartmentOptionViewModel> departments) =>
        Departments = departments.Select(d => new SelectListItem(d.Name, d.Id.ToString())).ToList();
}