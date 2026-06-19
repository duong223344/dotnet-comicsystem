using ComicSys.Data;
using ComicSys.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicSys.Controllers;

public class ReportsController : Controller
{
    private readonly ComicSystemContext _context;

    public ReportsController(ComicSystemContext context)
    {
        _context = context;
    }

    // GET: Reports/RentalReport
    public async Task<IActionResult> RentalReport(DateTime? startDate, DateTime? endDate)
    {
        var model = new RentalReportViewModel
        {
            StartDate = startDate,
            EndDate = endDate
        };

        if (startDate.HasValue && endDate.HasValue)
        {
            var end = endDate.Value.Date.AddDays(1).AddTicks(-1);

            model.Rows = await _context.RentalDetails
                .Include(d => d.Rental).ThenInclude(r => r!.Customer)
                .Include(d => d.ComicBook)
                .Where(d => d.Rental!.RentalDate >= startDate.Value.Date && d.Rental!.RentalDate <= end)
                .OrderBy(d => d.Rental!.RentalDate)
                .Select(d => new RentalReportRow
                {
                    BookName = d.ComicBook!.Name,
                    RentalDate = d.Rental!.RentalDate,
                    ReturnDate = d.Rental!.ReturnDate,
                    CustomerName = d.Rental!.Customer!.FullName,
                    Quantity = d.Quantity
                })
                .ToListAsync();
        }

        return View(model);
    }
}
