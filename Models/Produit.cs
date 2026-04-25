namespace G2web.Models
{
    public class Produit
    {
        int id;
                string nom;
        string description;
        double prix;
        string image;
        Categorie categorie;
        public int Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Description { get => description; set => description = value; }
        public double Prix { get => prix; set => prix = value; }
        public string Image { get => image; set => image = value; }
        public Categorie Categorie { get => categorie; set => categorie = value; }
    }
}
