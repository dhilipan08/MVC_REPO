using EFCoreEmptyControllers.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace EFCoreEmptyControllers.Repository
{
    public class BookRepository : IBookAuthor<Book>
    {
        private readonly BookAuthContext _context;
        public BookRepository(BookAuthContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Book>> GetAll()
        {
            IEnumerable<Book> lsbooks = await _context.Books.ToListAsync();
            return lsbooks;
        }
        public async Task<Book> GetById(int id)
        {
            Book book = await _context.Books.FirstOrDefaultAsync(p => p.bookId == id) ?? throw new KeyNotFoundException("Key Not Found");
            return book;
        }
        public async Task Create(Book book)
        {
            await _context.AddAsync(book);
            await _context.SaveChangesAsync();
        }
        public async Task Edit(int id,Book book)
        {
            var book2 = await _context.Books.FirstOrDefaultAsync(p => p.bookId == id) ?? throw new KeyNotFoundException("Key Not Found");
            book2.bookId = book.bookId;
            book2.title = book.title;
            book2.authorId = book.authorId;
            book2.price = book.price;
            book2.publishDate = book.publishDate;
            await _context.SaveChangesAsync();
        }
        public async Task Delete(Book book)
        {
            _context.Remove(book);
            await _context.SaveChangesAsync();
        }
    }
}
