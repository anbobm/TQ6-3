using Microsoft.EntityFrameworkCore;

class Db : DbContext
{
    public DbSet<Buch> Bücher { get; set; }

    public DbSet<Autor> Autoren { get; set; }

    public DbSet<Exemplar> Exemplare { get; set; }

    public DbSet<Mitglied> Mitglieder { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite("Data Source=database.db");
}