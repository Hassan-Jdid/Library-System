using LibraryAPI.Data;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public ReportsController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet("summary")]
        public IActionResult GetSummary()
        {
            var summary = new
            {
                TotalBooks = _context.Books.Count(),
                TotalReaders = _context.Readers.Count(),
                TotalBorrowRecords = _context.BorrowRecords.Count(),
                BorrowedBooks = _context.BorrowRecords.Count(b => b.IsReturned == false),
                ReturnedBooks = _context.BorrowRecords.Count(b => b.IsReturned == true)
            };

            return Ok(summary);
        }
    }
}