using ComicSys.Data;
using ComicSys.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicSys.Controllers;

public class ComicBooksController : Controller
{
    private readonly ComicSystemContext _context;

    public ComicBooksController(ComicSystemContext context)
    {
        _context = context;
    }

    // GET: ComicBooks
    public async Task<IActionResult> Index(string? search)
    {
        var books = _context.ComicBooks.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            books = books.Where(b => b.Name.Contains(search) || (b.Author != null && b.Author.Contains(search)));
        }
        ViewData["Search"] = search;
        return View(await books.OrderBy(b => b.Name).ToListAsync());
    }

    // GET: ComicBooks/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var comicBook = await _context.ComicBooks.FirstOrDefaultAsync(b => b.Id == id);
        if (comicBook == null) return NotFound();
        return View(comicBook);
    }

    // GET: ComicBooks/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ComicBooks/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Author,PricePerDay,QuantityInStock")] ComicBook comicBook)
    {
        if (ModelState.IsValid)
        {
            _context.Add(comicBook);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(comicBook);
    }

    // GET: ComicBooks/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var comicBook = await _context.ComicBooks.FindAsync(id);
        if (comicBook == null) return NotFound();
        return View(comicBook);
    }

    // POST: ComicBooks/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Author,PricePerDay,QuantityInStock")] ComicBook comicBook)
    {
        if (id != comicBook.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(comicBook);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.ComicBooks.AnyAsync(b => b.Id == comicBook.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(comicBook);
    }

    // GET: ComicBooks/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var comicBook = await _context.ComicBooks.FirstOrDefaultAsync(b => b.Id == id);
        if (comicBook == null) return NotFound();
        return View(comicBook);
    }

    // POST: ComicBooks/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var comicBook = await _context.ComicBooks.FindAsync(id);
        if (comicBook != null)
        {
            _context.ComicBooks.Remove(comicBook);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
