using System.ComponentModel.DataAnnotations;

namespace tamrin1;

public class Products
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string? Title { get; set; }
    [Required]
    public decimal? Price { get; set; }
}