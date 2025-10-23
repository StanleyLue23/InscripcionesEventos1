using System.Collections.Generic;
using System.Data.Entity;

namespace InscripcionesEventos.Models
{
    public class ApplicationDbContext : DbContext
    {
        // Nombre de la cadena de conexión en Web.config
        public ApplicationDbContext() : base("DefaultConnection")
        {
        }

        public DbSet<Evento> Eventos { get; set; }
    }
}
