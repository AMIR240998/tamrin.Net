using System.Reflection.PortableExecutable;

namespace tamrin1.Models;

public class LoginDto
{
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public Guid Guid { get; set; }
    public DateTime ExpireTime  { get; set; }
}