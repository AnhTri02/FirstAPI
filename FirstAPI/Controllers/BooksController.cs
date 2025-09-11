using FirstAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        static private List<Book> books = new List<Book>
        {
            new Book
            {
                Id = 1,
                Title = "Solo Leveling",
                Author = "Chugong",
                YearPublished = 2016
            },
            new Book
            {
                Id = 2,
                Title = "Kimetsu No Yaiba",
                Author = "Asian",
                YearPublished = 2019
            },
            new Book
            {
                Id = 3,
                Title = "One Piece",
                Author = "Oda",
                YearPublished = 1997
            },
            new Book
            {
                Id = 4,
                Title = "Naruto",
                Author = "Kishimoto",
                YearPublished = 1999

            },
            new Book
            {
                Id = 5,
                Title = "Attack On Titan",
                Author = "Isayama",
                YearPublished = 2009
            }
        };
        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);

        }
        [HttpPost]
        public ActionResult<Book> AddBook(Book newBook)
        {
            if (newBook == null)
            {
                return BadRequest();

            }
            books.Add(newBook);
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }
    }
}
