using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryAPI.Data;
using LibraryAPI.Models;

namespace LibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/books
    [HttpGet]
    public async Task<IActionResult> GetBooks()
    {
        var books = await _context.Book.ToListAsync();
        return Ok(books);
    }

    // GET: api/books/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBook(int id)
    {
        var book = await _context.Book.FindAsync(id);
        if (book == null) return NotFound();
        return Ok(book);
    }

    // POST: api/books
    [HttpPost]
    public async Task<IActionResult> AddBook(Book book)
    {
        _context.Book.Add(book);
        await _context.SaveChangesAsync();
        return Ok(book);
    }

    // PUT: api/books/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, Book updated)
    {
        var book = await _context.Book.FindAsync(id);
        if (book == null) return NotFound();

        book.Title = updated.Title;
        book.Author = updated.Author;
        book.Quantity = updated.Quantity;

        await _context.SaveChangesAsync();
        return Ok(book);
    }

    // DELETE: api/books/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Book.FindAsync(id);
        if (book == null) return NotFound();

        _context.Book.Remove(book);
        await _context.SaveChangesAsync();
        return Ok("Deleted successfully");
    }
}