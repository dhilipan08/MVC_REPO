using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreEmptyControllers.Models
{
    public class Book
    {
        [Key]
        public int bookId { get; set; }
        public string title { get; set; }
        public decimal price { get; set; }
        public DateOnly publishDate { get; set; }
        public int authorId { get; set; }
        [ForeignKey("authorId")]
        public Author author { get; set; }
    }
}
