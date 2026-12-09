using System.ComponentModel.DataAnnotations;

namespace BootcampCLT.Requests;

// Representa los datos recibidos al crear o actualizar un producto.
public class ProductRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public decimal? Price { get; set; }

    [Required]
    public int? Stock { get; set; }
}