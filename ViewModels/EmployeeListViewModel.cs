using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeCrudApps.ViewModels;

public class EmployeeListViewModel
{
    public List<EmployeeListItemViewModel> Items { get; set; } = new();
    public string? Search { get; set; }
    public int? DepartmentId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public IEnumerable<SelectListItem> Departments { get; set; } = new List<SelectListItem>();
}