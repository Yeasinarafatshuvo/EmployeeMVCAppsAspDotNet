using EmployeeCrudApps.Models;

namespace EmployeeCrudApps.Data.Seeds;

public static class DepartmentSeed
{
    public static readonly Department[] Data =
    {
        new() { Id = 1, Name = "IT" },
        new() { Id = 2, Name = "HR" },
        new() { Id = 3, Name = "Accounts" },
        new() { Id = 4, Name = "Marketing" }
    };
}