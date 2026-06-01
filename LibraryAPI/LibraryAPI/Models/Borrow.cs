using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models
{
    public class Borrow
    {
        [Key]
        public int Id { get; set; }

        public string BookTitle { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime ReturnDate { get; set; }

        public string Status { get; set; }
    }
}