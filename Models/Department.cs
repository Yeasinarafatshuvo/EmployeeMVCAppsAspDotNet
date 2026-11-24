using EmployeeCrudApps.Common;

namespace EmployeeCrudApps.Models;

public class Department : BaseEntity
{
    public string Name {get; set;} = String.Empty;
    public ICollection<Employee> Employees  { get; set; } = new List<Employee>();
}