using EmployeeCrudApps.Models;

namespace EmployeeCrudApps.ViewModels;

public class EmployeeDetailsViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public DateTime JoinDate { get; set; }
    public Gender Gender { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}