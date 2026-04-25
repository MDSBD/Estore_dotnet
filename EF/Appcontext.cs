using G2web.Models;
using Microsoft.EntityFrameworkCore;

namespace G2web.EF
{
    public class Appcontext: DbContext
    {
        public Appcontext()
        {
        }
        public Appcontext(DbContextOptions<Appcontext> options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("server=localhost;database=G22026;user=root");
        }

        public DbSet<Categorie> Categorie { get; set; }
        public DbSet<Produit> Produit { get; set; }
    }
}
