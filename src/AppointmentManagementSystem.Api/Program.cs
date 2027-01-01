using AppointmentManagementSystem.Modules.Appointment.Infrastructure;
using AppointmentManagementSystem.Modules.Client.Infrastructure;
using AppointmentManagementSystem.Modules.Identity.Infrastructure;
using AppointmentManagementSystem.Modules.Identity.Infrastructure.Persistence;
using AppointmentManagementSystem.Modules.Identity.Infrastructure.Seeding;
using AppointmentManagementSystem.Modules.Organization.Infrastructure;
using AppointmentManagementSystem.Modules.Organization.Infrastructure.Persistence;
using AppointmentManagementSystem.Modules.Organization.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIdentityInfrastructure(builder.Configuration);
builder.Services.AddOrganizationInfrastructure(builder.Configuration);
builder.Services.AddClientInfrastructure(builder.Configuration);
builder.Services.AddAppointmentInfrastructure(builder.Configuration);
builder.Services.AddControllers();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        "Department.Manage",
        policy => policy.RequireClaim("permission", "Department.Manage"));
    options.AddPolicy(
        "Employee.Manage",
        policy => policy.RequireClaim("permission", "Employee.Manage"));
});

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var identityDbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    await identityDbContext.Database.MigrateAsync();

    var identitySeeder = scope.ServiceProvider.GetRequiredService<IIdentitySeeder>();
    await identitySeeder.SeedAsync();

    var organizationDbContext = scope.ServiceProvider.GetRequiredService<OrganizationDbContext>();
    await organizationDbContext.Database.MigrateAsync();

    var roleIds = await identityDbContext.Roles
        .AsNoTracking()
        .ToDictionaryAsync(role => role.Name!, role => role.Id);

    var organizationSeeder = scope.ServiceProvider.GetRequiredService<IOrganizationSeeder>();
    await organizationSeeder.SeedAsync(roleIds);
}

app.Run();
