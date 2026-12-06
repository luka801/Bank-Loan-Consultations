using LoanDesk.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Data;

public class DBcontext(DbContextOptions<DBcontext> options) : DbContext(options)
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<LoanOfficer> LoanOfficers { get; set; }
    public DbSet<LoanProduct> LoanProducts { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DBcontext).Assembly);
    }
}
