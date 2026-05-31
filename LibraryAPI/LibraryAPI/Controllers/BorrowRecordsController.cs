using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
            var records = _context.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.Reader)
                .ToList();

            return Ok(records);
        }

        [HttpPost]
        public IActionResult AddBorrowRecord(BorrowRecord borrowRecord)
        {
            Book book = _context.Books.Find(borrowRecord.BookId);

            if (book == null)
            {
                return NotFound("Book not found.");
            }

            if (book.Quantity <= 0)
            {
                return BadRequest("Book is not available.");
            }

            borrowRecord.BorrowDate = DateTime.Now;
            borrowRecord.IsReturned = false;

            book.Quantity = book.Quantity - 1;

            _context.BorrowRecords.Add(borrowRecord);
            _context.SaveChanges();

            return Ok(borrowRecord);
        }

        [HttpPut("return/{id}")]
        public IActionResult ReturnBook(int id)
        {
            BorrowRecord record = _context.BorrowRecords.Find(id);

            if (record == null)
            {
                return NotFound();
            }

            if (record.IsReturned == true)
            {
                return BadRequest("Book already returned.");
            }

            Book book = _context.Books.Find(record.BookId);

            if (book != null)
            {
                book.Quantity = book.Quantity + 1;
            }

            record.IsReturned = true;
            record.ReturnDate = DateTime.Now;

            _context.SaveChanges();

            return Ok(record);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBorrowRecord(int id)
        {
            BorrowRecord record = _context.BorrowRecords.Find(id);

            if (record == null)
            {
                return NotFound();
            }

            _context.BorrowRecords.Remove(record);
            _context.SaveChanges();

            return Ok();
        }
    }
}