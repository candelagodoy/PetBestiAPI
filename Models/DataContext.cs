using Microsoft.EntityFrameworkCore;

namespace PetBestiAPI.Models
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<EstadoMascota> EstadosMascota { get; set; }
        public DbSet<EstadoAdopcion> EstadosAdopcion { get; set; }
        public DbSet<EstadoTransito> EstadosTransito { get; set; }
        public DbSet<SolicitudAdopcion> SolicitudesAdopcion { get; set; }
        public DbSet<SolicitudTransito> SolicitudesTransito { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}