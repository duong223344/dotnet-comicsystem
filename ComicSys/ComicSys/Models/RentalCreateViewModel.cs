using System.ComponentModel.DataAnnotations;

namespace ComicSys.Models;

public class RentalCreateViewModel
{
    [Required]
    [Display(Name = "Customer")]
    public int CustomerId { get; set; }

    [Display(Name = "Rental date")]
    [DataType(DataType.Date)]
    public DateTime RentalDate { get; set; } = DateTime.Today;

    [Display(Name = "Return date")]
    [DataType(DataType.Date)]
    public DateTime ReturnDate { get; set; } = DateTime.Today.AddDays(7);

    public List<RentalLineInput> Lines { get; set; } = new() { new RentalLineInput() };
}

public class RentalLineInput
{
    [Display(Name = "Comic book")]
    public int ComicBookId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Price per day")]
    [Range(0, double.MaxValue)]
    public decimal PricePerDay { get; set; }
}
