using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowRecordsController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BorrowRecordsController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetBorrowRecords()
        {
            return Ok(_context.Borrow.ToList());
        }

        [HttpPost]
        public IActionResult BorrowBook(Borrow borrow)
        {
            Book book = _context.Books.FirstOrDefault(b => b.Title == borrow.BookTitle);

            if (book == null)
            {
                return NotFound("Book not found.");
            }

            if (book.Quantity <= 0)
            {
                return BadRequest("This book is not available.");
            }

            book.Quantity = book.Quantity - 1;

            borrow.BorrowDate = DateTime.Now;
            borrow.ReturnDate = DateTime.Now.AddDays(14);
            borrow.Status = "Borrowed";

            _context.Borrow.Add(borrow);
            _context.SaveChanges();

            return Ok(borrow);
        }
    }
}