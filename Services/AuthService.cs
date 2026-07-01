using tamrin1.InterFaces;
using tamrin1.Models;

namespace tamrin1.Services;

public class AuthService : IAuthService
{
    private static readonly List<RegisterDto> RegList = [];
    private static readonly List<LoginDto> LoginList = [];
    public void Register(RegisterDto registerDto)
    {
        RegList.Add(registerDto);
    }

    public Guid? Login(LoginDto loginDto)
    {
        LoginDto log = new LoginDto();
        for (int i = 0; i < RegList.Count; i++)
        {
            if (RegList[i].UserName == loginDto.UserName && RegList[i].Password == loginDto.Password)
            {
                {
                    log.UserName = RegList[i].UserName;
                    log.Password = RegList[i].Password;
                    log.Guid = Guid.NewGuid();
                    log.ExpireTime = DateTime.Now.AddDays(7);
                };
                LoginList.Add(log);
            }
        }
        return log.Guid;
    }

    public bool IsValidGuid(Guid guid)
    {
        var user = LoginList.FirstOrDefault(x => x.Guid == guid);
        if(user == null)
            return false;
        if (user.ExpireTime < DateTime.Now)
            return false;
        return true;
    }
}