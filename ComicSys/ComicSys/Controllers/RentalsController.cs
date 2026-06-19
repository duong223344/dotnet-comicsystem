using ComicSys.Data;
using ComicSys.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComicSys.Controllers;

public class RentalsController : Controller
{
    private readonly ComicSystemContext _context;

    public RentalsController(ComicSystemContext context)
    {
        _context = context;
    }

    // GET: Rentals
    public async Task<IActionResult> Index()
    {
        var rentals = await _context.Rentals
            .Include(r => r.Customer)
            .Include(r => r.RentalDetails).ThenInclude(d => d.ComicBook)
            .OrderByDescending(r => r.RentalDate)
            .ToListAsync();
        return View(rentals);
    }

    // GET: Rentals/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropDowns();
        return View(new RentalCreateViewModel());
    }

    // POST: Rentals/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RentalCreateViewModel model)
    {
        model.Lines = model.Lines?.Where(l => l.ComicBookId != 0 && l.Quantity > 0).ToList() ?? new();

        if (model.Lines.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Please add at least one comic book to rent.");
        }
        if (model.ReturnDate < model.RentalDate)
        {
            ModelState.AddModelError(nameof(model.ReturnDate), "Return date must be on or after the rental date.");
        }
        if (!await _context.Customers.AnyAsync(c => c.Id == model.CustomerId))
        {
            ModelState.AddModelError(nameof(model.CustomerId), "Please select a valid customer.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropDowns();
            return View(model);
        }

        var rental = new Rental
        {
            CustomerId = model.CustomerId,
            RentalDate = model.RentalDate,
            ReturnDate = model.ReturnDate,
            RentalDetails = model.Lines.Select(l => new RentalDetail
            {
                ComicBookId = l.ComicBookId,
                Quantity = l.Quantity,
                PricePerDay = l.PricePerDay
            }).ToList()
        };

        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Rentals/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var rental = await _context.Rentals
            .Include(r => r.Customer)
            .Include(r => r.RentalDetails).ThenInclude(d => d.ComicBook)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (rental == null) return NotFound();
        return View(rental);
    }

    private async Task PopulateDropDowns()
    {
        ViewBag.Customers = new SelectList(await _context.Customers.OrderBy(c => c.FullName).ToListAsync(), "Id", "FullName");
        ViewBag.ComicBooks = await _context.ComicBooks.OrderBy(b => b.Name).ToListAsync();
    }
}
