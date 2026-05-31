using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReadersController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public ReadersController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetReaders()
        {
            return Ok(_context.Readers.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetReader(int id)
        {
            Reader reader = _context.Readers.Find(id);

            if (reader == null)
            {
                return NotFound();
            }

            return Ok(reader);
        }

        [HttpPost]
        public IActionResult AddReader(Reader reader)
        {
            _context.Readers.Add(reader);
            _context.SaveChanges();

            return Ok(reader);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateReader(int id, Reader reader)
        {
            Reader existingReader = _context.Readers.Find(id);

            if (existingReader == null)
            {
                return NotFound();
            }

            existingReader.FullName = reader.FullName;
            existingReader.PhoneNumber = reader.PhoneNumber;
            existingReader.Email = reader.Email;

            _context.SaveChanges();

            return Ok(existingReader);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteReader(int id)
        {
            Reader reader = _context.Readers.Find(id);

            if (reader == null)
            {
                return NotFound();
            }

            _context.Readers.Remove(reader);
            _context.SaveChanges();

            return Ok();
        }

        [HttpGet("search/{text}")]
        public IActionResult SearchReaders(string text)
        {
            var readers = _context.Readers
                .Where(r => r.FullName.Contains(text) ||
                            r.PhoneNumber.Contains(text) ||
                            r.Email.Contains(text))
                .ToList();

            return Ok(readers);
        }
    }
}