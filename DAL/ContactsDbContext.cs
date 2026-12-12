
using Microsoft.EntityFrameworkCore;

public class ContactsDbContext : DbContext
{
    public DbSet<Contact> Contacts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.\\SQLEXPRESS;Database=ContactsDb;Trusted_Connection=True;TrustServerCertificate=True");
    }
}