using EmployeeOnboarding.Api.Models;
using EmployeeOnboarding.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeOnboarding.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeMessagePublisher _publisher;

    public EmployeesController(EmployeeMessagePublisher publisher)
    {
        _publisher = publisher;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee(
        [FromBody] Employee employee)
    {
        if (string.IsNullOrWhiteSpace(employee.EmployeeId))
        {
            return BadRequest("Employee ID is required.");
        }

        await _publisher.PublishEmployeeAsync(employee);

        return Accepted(new
        {
            message = "Employee event published successfully.",
            employeeId = employee.EmployeeId
        });
    }
}