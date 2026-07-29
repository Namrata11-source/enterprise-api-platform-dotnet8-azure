using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Asp.Versioning;

namespace EnterpriseApiPlatform.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/auth")]
[ApiVersion("1.0")]
public class AuthController : ControllerBase
{
    [HttpPost("token")]
    public IActionResult Token()
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("super-secret-key-123456789"));

        var token = new JwtSecurityToken(
            claims: new[] { new Claim(ClaimTypes.Name, "admin") },
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256));

        return Ok(new
        {
            access_token = new JwtSecurityTokenHandler().WriteToken(token)
        });
    }
}
