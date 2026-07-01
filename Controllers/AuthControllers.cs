using Microsoft.AspNetCore.Mvc;
using tamrin1.InterFaces;
using tamrin1.Models;

namespace tamrin1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthControllers(IAuthService authService) : ControllerBase
{
    [HttpPost]
    public IActionResult Register(RegisterDto registerDto)
    {
        authService.Register(registerDto);
        return Ok(); 
    }
    [HttpPost("login")]
    public IActionResult Login(LoginDto loginDto)
    {
        var result = authService.Login(loginDto);
        return Ok(result);
    }

    [HttpPost("IsValid")]
    public bool IsValidGuid(Guid guid)
    {
        var result = authService.IsValidGuid(guid);
        return result;
    }
}
