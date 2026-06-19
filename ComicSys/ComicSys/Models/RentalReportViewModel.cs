using System.ComponentModel.DataAnnotations;

namespace ComicSys.Models;

public class RentalReportViewModel
{
    [Display(Name = "Start date")]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [Display(Name = "End date")]
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    public List<RentalReportRow> Rows { get; set; } = new();
}
