using EmployeeCrudApps.Services;
using EmployeeCrudApps.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeCrudApps.Controllers;

[Route("employees")]
public class EmployeesController : Controller
{
    private const int PageSize = 10;
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service) => _service = service;

    // GET /employees?search=rahim&departmentId=1&page=2
    [HttpGet("")]
    public async Task<IActionResult> Index(string? search, int? departmentId, int page = 1)
    {
        if (page < 1) page = 1;
        var model = await _service.GetPagedAsync(search, departmentId, page, PageSize);
        return View(model);
    }

    // GET /employees/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _service.GetDetailsAsync(id);
        return model is null ? NotFound() : View(model);
    }

    // GET /employees/create
    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var vm = new EmployeeFormViewModel
        {
            JoinDate = DateTime.Today,
            Departments = await _service.GetDepartmentsAsync()
        };
        return View(vm);
    }

    // POST /employees/create
    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeFormViewModel vm)
    {
        if (await _service.EmailExistsAsync(vm.Email))
            ModelState.AddModelError(nameof(vm.Email), "This email is already in use.");

        if (!ModelState.IsValid)
        {
            vm.Departments = await _service.GetDepartmentsAsync();
            return View(vm);
        }

        await _service.CreateAsync(vm);
        TempData["Success"] = "Employee created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET /employees/5/edit
    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _service.GetFormAsync(id);
        if (vm is null) return NotFound();

        vm.Departments = await _service.GetDepartmentsAsync();
        return View(vm);
    }

    // POST /employees/5/edit
    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmployeeFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (await _service.EmailExistsAsync(vm.Email, vm.Id))
            ModelState.AddModelError(nameof(vm.Email), "This email is already in use.");

        if (!ModelState.IsValid)
        {
            vm.Departments = await _service.GetDepartmentsAsync();
            return View(vm);
        }

        if (!await _service.UpdateAsync(vm)) return NotFound();

        TempData["Success"] = "Employee updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET /employees/5/delete
    [HttpGet("{id:int}/delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.GetDetailsAsync(id);
        return model is null ? NotFound() : View(model);
    }

    // POST /employees/5/delete
    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (deleted) TempData["Success"] = "Employee deleted successfully.";
        else TempData["Error"] = "Employee not found.";

        return RedirectToAction(nameof(Index));
    }
}