using Microsoft.EntityFrameworkCore;
using Gestion_Restaurantes.Models;

namespace Gestion_Restaurantes.Data
{
    public class RestauranteContext : DbContext
    {
        public RestauranteContext(DbContextOptions<RestauranteContext> options)
            : base(options)
        {

        }

        public DbSet<Menu> Menus { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
    }
}
