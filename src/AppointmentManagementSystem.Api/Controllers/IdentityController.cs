using AppointmentManagementSystem.Modules.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentManagementSystem.Api.Controllers;

[ApiController]
[Route("api/identity")]
public sealed class IdentityController(
    SignInManager<ApplicationUser> signInManager) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await signInManager.PasswordSignInAsync(
            request.Email,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true);

        cancellationToken.ThrowIfCancellationRequested();

        return result.Succeeded
            ? Ok(new LoginResponse("Login successful"))
            : Unauthorized();
    }
}

/// <summary>Payload for employee login.</summary>
public sealed record LoginRequest(
    string Email,
    string Password);

/// <summary>Response returned after successful employee login.</summary>
public sealed record LoginResponse(
    string Message);
