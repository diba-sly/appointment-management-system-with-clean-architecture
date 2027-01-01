using AppointmentManagementSystem.Modules.Organization.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Api.Controllers;

[ApiController]
[Route("api/departments")]
[Authorize(Policy = "Department.Manage")]
public sealed class DepartmentsController(
    OrganizationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<DepartmentListItemResponse[]>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DepartmentListItemResponse[]>> GetAll(
        CancellationToken cancellationToken)
    {
        var departments = await dbContext.Departments
            .AsNoTracking()
            .OrderBy(department => department.Title)
            .Select(department => new DepartmentListItemResponse(
                department.UniqueId,
                department.Title,
                department.Description,
                dbContext.Services
                    .Where(service => service.DepartmentId == department.UniqueId)
                    .OrderBy(service => service.Title)
                    .Select(service => new DepartmentServiceResponse(
                        service.UniqueId,
                        service.Title,
                        service.Description))
                    .ToArray()))
            .ToArrayAsync(cancellationToken);

        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<DepartmentListItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DepartmentListItemResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var department = await dbContext.Departments
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.UniqueId == id,
                cancellationToken);

        if (department is null)
        {
            return NotFound();
        }

        var services = await dbContext.Services
            .AsNoTracking()
            .Where(service => service.DepartmentId == department.UniqueId)
            .OrderBy(service => service.Title)
            .Select(service => new DepartmentServiceResponse(
                service.UniqueId,
                service.Title,
                service.Description))
            .ToArrayAsync(cancellationToken);

        return Ok(new DepartmentListItemResponse(
            department.UniqueId,
            department.Title,
            department.Description,
            services));
    }

}

/// <summary>Department returned by the API.</summary>
public sealed record DepartmentResponse(
    int UniqueId,
    string Title,
    string? Description);

/// <summary>Service belonging to a department.</summary>
public sealed record DepartmentServiceResponse(
    int UniqueId,
    string Title,
    string? Description);

/// <summary>Department and its services.</summary>
public sealed record DepartmentListItemResponse(
    int UniqueId,
    string Title,
    string? Description,
    IReadOnlyCollection<DepartmentServiceResponse> Services);
