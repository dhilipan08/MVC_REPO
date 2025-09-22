using Microsoft.EntityFrameworkCore;

namespace EFCoreEmptyControllers.Models
{
    public class BookAuthContext :DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        public BookAuthContext(DbContextOptions<BookAuthContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //connection string
            optionsBuilder.UseSqlServer("data source=LAPTOP-7HL6VNO3;initial catalog=EFcore;integrated security=true;trust server certificate=true;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //model setup
            modelBuilder.Entity<Author>()
                .HasData(
                
                    new Author { authorId = 1, AuthorName = "kishore" },
                    new Author { authorId = 2, AuthorName = "karthi" },
                    new Author { authorId = 3, AuthorName = "kanish" }
                );
            modelBuilder.Entity<Book>()
                .HasData(
                new Book { bookId = 1, title = "erty", price = 450, publishDate = new DateOnly(2020, 05, 12), authorId = 1 },
                new Book { bookId = 2, title = "fghjk",price =500,publishDate = new DateOnly(2003,03,11),authorId = 2});



        }
        
    }
}
