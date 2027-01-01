using AppointmentManagementSystem.Modules.Organization.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Api.Controllers;

[ApiController]
[Route("api/services")]
[Authorize(Policy = "Department.Manage")]
public sealed class ServicesController(
    OrganizationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ServiceResponse[]>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse[]>> GetAll(
        [FromQuery] int? departmentId,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Services.AsNoTracking();

        if (departmentId.HasValue)
        {
            query = query.Where(
                service => service.DepartmentId == departmentId.Value);
        }

        var services = await query
            .OrderBy(service => service.Title)
            .Select(service => new ServiceResponse(
                service.UniqueId,
                service.DepartmentId,
                service.Title,
                service.Description))
            .ToArrayAsync(cancellationToken);

        return Ok(services);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ServiceResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var service = await dbContext.Services
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.UniqueId == id,
                cancellationToken);

        if (service is null)
        {
            return NotFound();
        }

        return Ok(new ServiceResponse(
            service.UniqueId,
            service.DepartmentId,
            service.Title,
            service.Description));
    }

}

/// <summary>Department service returned by the API.</summary>
public sealed record ServiceResponse(
    int UniqueId,
    int DepartmentId,
    string Title,
    string? Description);
