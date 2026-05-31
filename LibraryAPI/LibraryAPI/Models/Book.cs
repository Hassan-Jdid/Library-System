using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace LibraryAPI.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(20)]
        public string Title { get; set; }
      
        public string Author { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
       
    }
}