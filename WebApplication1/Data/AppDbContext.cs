using ContactsApi.Models;
using Microsoft.EntityFrameworkCore;


namespace ContactsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) // read about later
        {
            
        }
        public DbSet<Contacts> contacts {  get; set; }
        protected AppDbContext()
        {
        }
    }
}
