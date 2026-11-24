using EmployeeCrudApps.Common;
namespace EmployeeCrudApps.Models;


public class Employee : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public DateTime JoinDate { get; set; }
    public Gender Gender { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
}