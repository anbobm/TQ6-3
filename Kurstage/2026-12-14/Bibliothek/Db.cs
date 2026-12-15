using Microsoft.EntityFrameworkCore;

class Db : DbContext
{
    public DbSet<Buch> Bücher { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite("Data Source=database.db");
}