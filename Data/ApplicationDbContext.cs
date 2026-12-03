using Microsoft.EntityFrameworkCore;
using SIMPEDAK.Models;

namespace SIMPEDAK.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<AlatKesehatan> AlatKesehatans => Set<AlatKesehatan>();
        public DbSet<BarangMasuk> BarangMasuks => Set<BarangMasuk>();
        public DbSet<Permintaan> Permintaans => Set<Permintaan>();
        public DbSet<Distribusi> Distribusis => Set<Distribusi>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AlatKesehatan>()
                .Property(a => a.RowVersion)
                .IsRowVersion();

            modelBuilder.Entity<AuditLog>()
                .HasIndex(a => a.OccurredUtc);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<BarangMasuk>()
                .HasOne(b => b.AlatKesehatan)
                .WithMany(a => a.BarangMasuks)
                .HasForeignKey(b => b.IdAlat)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Permintaan>()
                .HasOne(p => p.User)
                .WithMany(u => u.Permintaans)
                .HasForeignKey(p => p.IdUser)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Permintaan>()
                .HasOne(p => p.AlatKesehatan)
                .WithMany(a => a.Permintaans)
                .HasForeignKey(p => p.IdAlat)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Permintaan>()
                .HasOne(p => p.Distribusi)
                .WithOne(d => d.Permintaan)
                .HasForeignKey<Distribusi>(d => d.IdPermintaan);

            modelBuilder.Entity<Distribusi>()
                .HasOne(d => d.User)
                .WithMany(u => u.Distribusis)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
