using G2web.Models;

namespace G2web.EF
{
    public interface IDao
    {
        public int addCategorie(Categorie c);
        public Categorie? findcat(int id);
        public List<Categorie> findallcat();
         public int updatecat(Categorie c);
         public int deletecat(int id);
        public List<Categorie> searchcat(string keyword);



    }
}
