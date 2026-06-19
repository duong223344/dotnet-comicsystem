using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComicSys.Models;

public class ComicBook
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Book name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Author { get; set; }

    [Display(Name = "Price per day")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PricePerDay { get; set; }

    [Display(Name = "Quantity in stock")]
    public int QuantityInStock { get; set; }

    public List<RentalDetail> RentalDetails { get; set; } = new();
}
