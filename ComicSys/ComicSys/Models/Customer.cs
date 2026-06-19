using System.ComponentModel.DataAnnotations;

namespace ComicSys.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "Register date")]
    [DataType(DataType.Date)]
    public DateTime RegisterDate { get; set; } = DateTime.Today;

    public List<Rental> Rentals { get; set; } = new();
}
