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
    public async Task<IActionResult> Index(
        string? search,
        int? departmentId,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        var model = await _service.GetPagedAsync(search, departmentId, page, PageSize, cancellationToken);
        return View(model);
    }

    // GET /employees/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var model = await _service.GetDetailsAsync(id, cancellationToken);
        return model is null ? NotFound() : View(model);
    }

    // GET /employees/create
    [HttpGet("create")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        var vm = new EmployeeFormViewModel
        {
            JoinDate = DateTime.Today
        };
        vm.PopulateDepartments(await _service.GetDepartmentsAsync(cancellationToken));
        return View(vm);
    }

    // POST /employees/create
    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        EmployeeFormViewModel vm,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            vm.PopulateDepartments(await _service.GetDepartmentsAsync(cancellationToken));
            return View(vm);
        }

        var result = await _service.CreateAsync(vm, cancellationToken);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField ?? string.Empty, result.ErrorMessage ?? "Unable to create employee.");
            vm.PopulateDepartments(await _service.GetDepartmentsAsync(cancellationToken));
            return View(vm);
        }

        TempData["Success"] = "Employee created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET /employees/5/edit
    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var vm = await _service.GetFormAsync(id, cancellationToken);
        if (vm is null) return NotFound();

        vm.PopulateDepartments(await _service.GetDepartmentsAsync(cancellationToken));
        return View(vm);
    }

    // POST /employees/5/edit
    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        EmployeeFormViewModel vm,
        CancellationToken cancellationToken = default)
    {
        if (id != vm.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            vm.PopulateDepartments(await _service.GetDepartmentsAsync(cancellationToken));
            return View(vm);
        }

        var result = await _service.UpdateAsync(vm, cancellationToken);
        if (result.IsNotFound) return NotFound();

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField ?? string.Empty, result.ErrorMessage ?? "Unable to update employee.");
            vm.PopulateDepartments(await _service.GetDepartmentsAsync(cancellationToken));
            return View(vm);
        }

        TempData["Success"] = "Employee updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET /employees/5/delete
    [HttpGet("{id:int}/delete")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var model = await _service.GetDetailsAsync(id, cancellationToken);
        return model is null ? NotFound() : View(model);
    }

    // POST /employees/5/delete
    [HttpPost("{id:int}/delete"), ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _service.DeleteAsync(id, cancellationToken);

        if (deleted) TempData["Success"] = "Employee deleted successfully.";
        else TempData["Error"] = "Employee not found or already deleted.";

        return RedirectToAction(nameof(Index));
    }
}