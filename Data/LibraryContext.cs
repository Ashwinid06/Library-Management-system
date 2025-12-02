using Microsoft.EntityFrameworkCore;
using Library_Management_system.Model;

namespace Library_Management_system.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Bookscs> Books { get; set; }
    }
}

