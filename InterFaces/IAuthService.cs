using tamrin1.Models;

namespace tamrin1.InterFaces;

public interface IAuthService
{
    void Register(RegisterDto registerDto);
    Guid? Login(LoginDto loginDto);
    bool IsValidGuid(Guid guid);
}