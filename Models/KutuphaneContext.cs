using Microsoft.EntityFrameworkCore;

public class KutuphaneContext : DbContext
{
    public DbSet<Uye> Uyeler { get; set; }
    public DbSet<Kitap> Kitaplar { get; set; }
    public DbSet<OduncIslemi> OduncIslemleri { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        
        optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=KutuphaneOtomasyonuDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}