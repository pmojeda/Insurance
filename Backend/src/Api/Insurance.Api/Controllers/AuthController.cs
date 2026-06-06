using Insurance.Application.UseCases.Users.Login;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers;

// Endpoint HTTP de autenticación: delega en LoginUseCase y devuelve JWT (sin reglas de negocio aquí).
[ApiController]
[Route("api/auth")]
public sealed class AuthController(LoginUseCase loginUseCase) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var output = await loginUseCase.ExecuteAsync(new LoginInput
        {
            Email = request.Email,
            Password = request.Password
        }, cancellationToken);

        return Ok(new LoginResponse(output.AccessToken, output.ExpiresAt));
    }
}

// Contrato JSON de entrada/salida del login.
public sealed record LoginRequest(string Email, string Password);
public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt);
