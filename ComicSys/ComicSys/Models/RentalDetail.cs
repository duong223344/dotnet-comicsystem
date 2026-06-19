using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComicSys.Models;

public class RentalDetail
{
    public int Id { get; set; }

    [Required]
    public int RentalId { get; set; }
    public Rental? Rental { get; set; }

    [Required]
    [Display(Name = "Comic book")]
    public int ComicBookId { get; set; }
    public ComicBook? ComicBook { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Price per day")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PricePerDay { get; set; }
}
