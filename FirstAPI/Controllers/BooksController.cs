using FirstAPI.Data;
using FirstAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //static private List<Book> books = new List<Book>
        //{
        //    new Book
        //    {
        //        Id = 1,
        //        Title = "Solo Leveling",
        //        Author = "Chugong",
        //        YearPublished = 2016
        //    },
        //    new Book
        //    {
        //        Id = 2,
        //        Title = "Kimetsu No Yaiba",
        //        Author = "Asian",
        //        YearPublished = 2019
        //    },
        //    new Book
        //    {
        //        Id = 3,
        //        Title = "One Piece",
        //        Author = "Oda",
        //        YearPublished = 1997
        //    },
        //    new Book
        //    {
        //        Id = 4,
        //        Title = "Naruto",
        //        Author = "Kishimoto",
        //        YearPublished = 1999

        //    },
        //    new Book
        //    {
        //        Id = 5,
        //        Title = "Attack On Titan",
        //        Author = "Isayama",
        //        YearPublished = 2009
        //    },
        //    new Book
        //    {
        //        Id = 6,
        //        Title = "Bleach",
        //        Author = "Kubo",
        //        YearPublished = 2001
        //    }
        //};
        private readonly FirstAPIContext _context;
        public BooksController(FirstAPIContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);

        }
        [HttpPost]
        public async Task<ActionResult<Book>> AddBook(Book newBook)
        {
            if (newBook == null)
            {
                return BadRequest();

            }
            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook)
        {
            var existingBook = await _context.Books.FindAsync(id);
            if (existingBook == null)
            {
                return NotFound();
            }
            existingBook.Id = updatedBook.Id;
            existingBook.Title = updatedBook.Title;
            existingBook.Author = updatedBook.Author;
            existingBook.YearPublished = updatedBook.YearPublished;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var existingBook = await _context.Books.FindAsync(id);
            if (existingBook == null)
            {
                return NotFound();
            }
            _context.Books.Remove(existingBook);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
