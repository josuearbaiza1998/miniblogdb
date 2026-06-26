using Microsoft.EntityFrameworkCore;
using MiniBlogEntity.Models;

namespace MiniBlogEntity.Data
{
    public class BlogContext : DbContext
    {
        public BlogContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Autor> Autores { get; set; }
        public DbSet<Post> Posts { get; set; }

    }
}
