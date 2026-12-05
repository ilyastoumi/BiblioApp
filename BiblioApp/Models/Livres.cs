namespace BiblioApp.Models
{
    public class Livre
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int AnneePublication { get; set; }
        public string Genre { get; set; }
        public bool EstDisponible { get; set; }
    }
}
