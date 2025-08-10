
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Mvc1.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required]
        [StringLength(150)]
        public string AuthorName { get; set; }

        public string Country { get; set; }

        // Navigation property (One-to-Many)
        public ICollection<Book> Books { get; set; }
    }
}
