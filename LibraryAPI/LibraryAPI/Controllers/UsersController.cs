using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public UsersController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(_context.Users.ToList());
        }

        [HttpPost("login")]
        public IActionResult Login(User loginUser)
        {
            if (loginUser == null)
            {
                return BadRequest("No login data received.");
            }

            string username = loginUser.Username.Trim().ToLower();
            string password = loginUser.Password.Trim();

            User user = _context.Users.FirstOrDefault(u =>
                u.Username.Trim().ToLower() == username &&
                u.Password.Trim() == password
            );

            if (user == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(user);
        }

        [HttpPost]
        public IActionResult AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(user);
        }
    }
}