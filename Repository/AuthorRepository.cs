using EFCoreEmptyControllers.Interface;
using EFCoreEmptyControllers.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NuGet.Configuration;

namespace EFCoreEmptyControllers.Repository
{
    public class AuthorRepository : IBookAuthor<Author>
    {
        private readonly BookAuthContext _context;

        public AuthorRepository(BookAuthContext context)
        {
            _context = context;
        }

        public async Task<Author> GetById(int id)
        {
            Author author = await _context.Authors.FirstOrDefaultAsync(p => p.authorId == id) ?? throw new KeyNotFoundException("Key Not Found");
            return author;
        }
        public async Task Edit(int id, Author author)
        {
            Author author1 = await _context.Authors.FirstOrDefaultAsync(p => p.authorId == id) ?? throw new KeyNotFoundException("Key Not Found");
            author1.authorId = author.authorId;
            author1.AuthorName = author.AuthorName;
            _context.SaveChangesAsync();
        }
        public async Task Create(Author author)
        {
            await _context.AddAsync(author);
            await _context.SaveChangesAsync();
        }
        public async Task Delete(Author auth)
        {
            _context.Remove(auth);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Author>> GetAll()
        {
            IEnumerable<Author> lsauthors = await _context.Authors.ToListAsync();
            return lsauthors;
        }
    }
}

