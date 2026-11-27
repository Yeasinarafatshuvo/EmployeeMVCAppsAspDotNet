using System.ComponentModel.DataAnnotations;
using EmployeeCrudApps.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeCrudApps.ViewModels;

public class EmployeeFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 100 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^(?:\+?88)?01[3-9]\d{8}$", ErrorMessage = "Please enter a valid Bangladeshi mobile number (e.g. 01712345678).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Age is required.")]
    [Range(18, 65, ErrorMessage = "Age must be between 18 and 65.")]
    public int? Age { get; set; }

    [Required(ErrorMessage = "Salary is required.")]
    [Range(typeof(decimal), "1000", "1000000", ErrorMessage = "Salary must be between 1,000 and 1,000,000.")]
    public decimal? Salary { get; set; }

    [Required(ErrorMessage = "Join date is required.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Join Date")]
    public DateTime? JoinDate { get; set; }

    [Required(ErrorMessage = "Please select a gender.")]
    [EnumDataType(typeof(Gender), ErrorMessage = "Please select a valid gender.")]
    public Gender? Gender { get; set; }

    [Required(ErrorMessage = "Please select a department.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid department.")]
    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }

    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
    public string? Address { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [ValidateNever]
    public IEnumerable<SelectListItem> Departments { get; set; } = [];

    public void PopulateDepartments(IEnumerable<DepartmentOptionViewModel> departments) =>
        Departments = departments.Select(d => new SelectListItem(d.Name, d.Id.ToString())).ToList();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (JoinDate.HasValue)
        {
            var joinDateOnly = JoinDate.Value.Date;
            var today = DateTime.UtcNow.Date.AddDays(1); // Allow timezone tolerance up to today local time

            if (joinDateOnly > today)
            {
                yield return new ValidationResult(
                    "Join date cannot be in the future.",
                    [nameof(JoinDate)]);
            }
            else if (joinDateOnly < new DateTime(1970, 1, 1))
            {
                yield return new ValidationResult(
                    "Join date cannot be earlier than January 1, 1970.",
                    [nameof(JoinDate)]);
            }
        }
    }
}