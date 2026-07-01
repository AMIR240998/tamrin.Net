using System.ComponentModel.DataAnnotations;

namespace tamrin1;

public class Register
{
    [Required]
    public string? UserName { get; set; }
    [Required]
    public string? Password { get; set; }
}