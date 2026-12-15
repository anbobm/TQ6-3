using Microsoft.EntityFrameworkCore;

class Db : DbContext
{
    // unsere Tabelle heißt "Users" und enthält "User"-Objekte
    public DbSet<User> Users { get; set; }

    public DbSet<Gruppe> Gruppen { get; set; }

    // SQLite Datenbank konfigurieren
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite("Data Source=database.db");
}