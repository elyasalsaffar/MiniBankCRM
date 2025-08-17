using Microsoft.EntityFrameworkCore;
using MiniBankCRM.Models;

namespace MiniBankCRM.Data
{
    public class MiniBankContext : DbContext
    {
        public MiniBankContext(DbContextOptions<MiniBankContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}