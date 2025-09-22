using System.ComponentModel.DataAnnotations;

namespace EFCoreEmptyControllers.Models
{
    public class Author
    {
        [Key]
        public int authorId { get; set; }
        public string? AuthorName { get; set; }

        //navigation property
        public ICollection<Book>? books { get; set; }
    }
}
