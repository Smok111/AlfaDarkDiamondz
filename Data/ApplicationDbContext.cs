using Microsoft.EntityFrameworkCore;
using AlfaDarkDiamondz.Models;

namespace AlfaDarkDiamondz.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ============================
        // DBSETS
        // ============================
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Joya> Joyas { get; set; }

        // ============================
        // CONFIGURACIÓN DEL MODELO
        // ============================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Categoria -> Joya
            modelBuilder.Entity<Joya>()
                .HasOne(j => j.Categoria)
                .WithMany(c => c.Joyas)
                .HasForeignKey(j => j.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            // Índice único
            modelBuilder.Entity<Categoria>()
                .HasIndex(c => c.NombreCategoria)
                .IsUnique();

            // Seed Data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { IdCategoria = 1, NombreCategoria = "Anillos" },
                new Categoria { IdCategoria = 2, NombreCategoria = "Pulseras" },
                new Categoria { IdCategoria = 3, NombreCategoria = "Collares" },
                new Categoria { IdCategoria = 4, NombreCategoria = "Sets" },
                new Categoria { IdCategoria = 5, NombreCategoria = "Parejas" }
            );
        }
    }
}