using Microsoft.AspNetCore.Mvc;


namespace BiblioApp.Controllers
{
    
    public class LivresController : Controller
    {
        private static List<Models.Livre> Livres = new List<Models.Livre>
        {
            new Models.Livre { Id = 1, Titre = "Le Petit Prince", Auteur = "Antoine de Saint-Exupéry", AnneePublication = 1943, Genre = "Littérature", EstDisponible = true },
            new Models.Livre { Id = 2, Titre = "1984", Auteur = "George Orwell", AnneePublication = 1949, Genre = "Science-Fiction", EstDisponible = true },
            new Models.Livre { Id = 3, Titre = "Clean Code", Auteur = "Robert C. Martin", AnneePublication = 2008, Genre = "Informatique", EstDisponible = false },
            new Models.Livre { Id = 4, Titre = "L'Étranger", Auteur = "Albert Camus", AnneePublication = 1942, Genre = "Littérature", EstDisponible = true },
            new Models.Livre { Id = 5, Titre = "Dune", Auteur = "Frank Herbert", AnneePublication = 1965, Genre = "Science-Fiction", EstDisponible = true },
            new Models.Livre { Id = 6, Titre = "Le Comte de Monte-Cristo", Auteur = "Alexandre Dumas", AnneePublication = 1844, Genre = "Aventure", EstDisponible = true },
            new Models.Livre { Id = 7, Titre = "La Peste", Auteur = "Albert Camus", AnneePublication = 1947, Genre = "Littérature", EstDisponible = false },
            new Models.Livre { Id = 8, Titre = "Madame Bovary", Auteur = "Gustave Flaubert", AnneePublication = 1857, Genre = "Littérature", EstDisponible = true },
            new Models.Livre { Id = 9, Titre = "Germinal", Auteur = "Émile Zola", AnneePublication = 1885, Genre = "Littérature", EstDisponible = true },
            new Models.Livre { Id = 10, Titre = "Candide", Auteur = "Voltaire", AnneePublication = 1759, Genre = "Satire", EstDisponible = true },
            new Models.Livre { Id = 11, Titre = "Les Misérables", Auteur = "Victor Hugo", AnneePublication = 1862, Genre = "Littérature", EstDisponible = false },
            new Models.Livre { Id = 12, Titre = "Le Hobbit", Auteur = "J. R. R. Tolkien", AnneePublication = 1937, Genre = "Fantaisie", EstDisponible = true },
            new Models.Livre { Id = 13, Titre = "La Ferme des animaux", Auteur = "George Orwell", AnneePublication = 1945, Genre = "Fable", EstDisponible = true },
            new Models.Livre { Id = 14, Titre = "The Pragmatic Programmer", Auteur = "Andrew Hunt et David Thomas", AnneePublication = 1999, Genre = "Informatique", EstDisponible = true }
        };

        public static IReadOnlyList<Models.Livre> Catalogue => Livres;
   
        [HttpGet("livres")]
        public  IActionResult Index()
        {
            return View(Livres);
        }

        [HttpGet("livre/{id}")]
        public IActionResult Details(int id)
        {
            var livre = Livres.FirstOrDefault(l => l.Id == id);
            if (livre == null)
            {
                return NotFound("Livre introuvable");
            }

            return View(livre);
        }

        public IActionResult Aleatoire()
        {
            var livre = Livres[Random.Shared.Next(Livres.Count)];
            return RedirectToAction(nameof(Details), new { id = livre.Id });
        }
    
        
        [HttpGet("exporter")]
        public IActionResult ExporterJson()
        {
            return Json(Livres);
        }
        [HttpGet("content")]
        public IActionResult Content()
        {
            return Content( "API Bibliothèque v1.0 - Service opérationnel");
        }
    }
}
