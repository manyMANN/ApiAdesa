using CRUDApi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CRUDApi.DataContext
{
    public class ApplicationDbContext : IdentityDbContext<Usuario>
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Modulo>()
                .HasMany(m => m.Submodulos)
                .WithOne(s => s.Modulo)
                .HasForeignKey(s => s.ModuloId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Puesto> Puestos { get; set; }
        public DbSet<Modulo> Modulos { get; set; }
        public DbSet<Submodulo> Submodulos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Orden> Ordenes { get; set; }
        public DbSet<Modelo> Modelos { get; set; }
        public DbSet<Corrida> Corridas { get; set; }

    }
}
