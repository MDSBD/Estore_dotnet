using G2web.Models;

namespace G2web.EF
{
    public class DaoImpl : IDao
    {
        public int addCategorie(Categorie c)
        {
            using (var context = new Appcontext())
            {
                context.Categorie.Add(c);
                return context.SaveChanges();
            }
        }

        public int deletecat(int id)
        {
            using (var context = new Appcontext())
            {
                var cat = context.Categorie.Find(id);
                if (cat != null)
                {
                    context.Categorie.Remove(cat);
                    return context.SaveChanges();
                }
                return 0;
            }
        }

        public List<Categorie> findallcat()
        {
            using (var context = new Appcontext())
            {
                return context.Categorie.ToList();
            }
        }

        public Categorie? findcat(int id)
        {
            using (var context = new Appcontext())
            {
                return context.Categorie.Find(id);
            }
        }

        public List<Categorie> searchcat(string keyword)
        {
            using(var context = new Appcontext())
            {
                return context.Categorie
                    .Where(c => c.Nom.Contains(keyword)|| c.Description.Contains(keyword)).ToList();
            }
        }

        public int updatecat(Categorie c)
        {
            using (var context = new Appcontext())
            {
                var cat = context.Categorie.Find(c.Id);
                if (cat != null)
                {
                    cat.Nom = c.Nom;
                    cat.Description = c.Description;
                    cat.Image = c.Image;
                    return context.SaveChanges();
                }
                return 0;
            }
        }
    }
    
}
