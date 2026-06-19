using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComicSys.Models;

public class Rental
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Customer")]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Display(Name = "Rental date")]
    [DataType(DataType.Date)]
    public DateTime RentalDate { get; set; } = DateTime.Today;

    [Display(Name = "Return date")]
    [DataType(DataType.Date)]
    public DateTime ReturnDate { get; set; }

    public List<RentalDetail> RentalDetails { get; set; } = new();

    [NotMapped]
    public decimal TotalAmount => RentalDetails.Sum(d => d.Quantity * d.PricePerDay *
        Math.Max(1, (ReturnDate - RentalDate).Days));
}
