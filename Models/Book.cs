using Mvc1.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Mvc1.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }

        public decimal Price { get; set; }

        // Foreign Key
        public int AuthorId { get; set; }

        // Navigation property
        public Author Author { get; set; }
    }
}
