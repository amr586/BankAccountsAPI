using Microsoft.EntityFrameworkCore;
using BankAccountsAPI.Models;

namespace BankAccountsAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<Record> Records { get; set; }
    }
}
