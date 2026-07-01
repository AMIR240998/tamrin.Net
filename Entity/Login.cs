using System.ComponentModel.DataAnnotations;

namespace tamrin1;

public class Login
{
    [Required]
    public string? UserName { get; set; }
    [Required]
    public string? Password { get; set; }
    [Required]
    public Guid Guid { get; set; }
    [Required]
    public DateTime ExpireTime  { get; set; }
}