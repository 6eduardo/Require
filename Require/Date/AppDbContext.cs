using Microsoft.EntityFrameworkCore;
using Require.Models.Entities;

namespace Require.Date
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Request> Requests { get; set; }
        public DbSet<RequestItens> Itens { get; set; }
        public DbSet<RequestDetails> Details { get; set; }
        public DbSet<RequestType> RequestTypes { get; set; }
        public DbSet<RequestUser> RequestUsers { get; set; }
    }
}
