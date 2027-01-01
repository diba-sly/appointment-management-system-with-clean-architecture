using AppointmentManagementSystem.Modules.Identity.Infrastructure.Persistence;
using AppointmentManagementSystem.Modules.Organization.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Api.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize(Policy = "Employee.Manage")]
public sealed class EmployeesController(
    OrganizationDbContext organizationDb,
    IdentityDbContext identityDb) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<EmployeeListItemResponse[]>(StatusCodes.Status200OK)]
    public async Task<ActionResult<EmployeeListItemResponse[]>> GetAll(
        CancellationToken cancellationToken)
    {
        var employees = await organizationDb.Employees
            .AsNoTracking()
            .Include(employee => employee.DepartmentAssignments)
            .ThenInclude(assignment => assignment.Roles)
            .OrderBy(employee => employee.FullName)
            .ToArrayAsync(cancellationToken);

        var departmentIds = employees
            .SelectMany(employee => employee.DepartmentAssignments)
            .Select(assignment => assignment.DepartmentId)
            .Distinct()
            .ToArray();

        var departments = await organizationDb.Departments
            .AsNoTracking()
            .Where(department => departmentIds.Contains(department.UniqueId))
            .ToDictionaryAsync(
                department => department.UniqueId,
                department => department.Title,
                cancellationToken);

        var roleIds = employees
            .SelectMany(employee => employee.DepartmentAssignments)
            .SelectMany(assignment => assignment.Roles)
            .Select(role => role.RoleId)
            .Distinct()
            .ToArray();

        var roles = await identityDb.Roles
            .AsNoTracking()
            .Where(role => roleIds.Contains(role.Id))
            .ToDictionaryAsync(
                role => role.Id,
                role => role.Name!,
                cancellationToken);

        var response = employees.Select(employee =>
            new EmployeeListItemResponse(
                employee.UniqueId,
                employee.UserId,
                employee.FullName,
                employee.Email,
                employee.Phone,
                employee.DepartmentAssignments
                    .Select(assignment => new EmployeeDepartmentResponse(
                        assignment.DepartmentId,
                        departments.GetValueOrDefault(
                            assignment.DepartmentId,
                            "Unknown Department"),
                        assignment.Roles
                            .Select(role => roles.GetValueOrDefault(
                                role.RoleId,
                                "Unknown Role"))
                            .Distinct()
                            .OrderBy(roleName => roleName)
                            .ToArray()))
                    .OrderBy(department => department.DepartmentName)
                    .ToArray()))
            .ToArray();

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<EmployeeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var employee = await organizationDb.Employees
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.UniqueId == id,
                cancellationToken);

        if (employee is null)
        {
            return NotFound();
        }

        return Ok(new EmployeeResponse(
            employee.UniqueId,
            employee.UserId,
            employee.FullName,
            employee.Email,
            employee.Phone));
    }

}

/// <summary>Employee returned by the API.</summary>
public sealed record EmployeeResponse(
    int UniqueId,
    int UserId,
    string FullName,
    string Email,
    string? Phone);

/// <summary>Department and roles assigned to an employee.</summary>
public sealed record EmployeeDepartmentResponse(
    int DepartmentId,
    string DepartmentName,
    IReadOnlyCollection<string> Roles);

/// <summary>Employee with department and role assignments.</summary>
public sealed record EmployeeListItemResponse(
    int UniqueId,
    int UserId,
    string FullName,
    string Email,
    string? Phone,
    IReadOnlyCollection<EmployeeDepartmentResponse> Departments);
