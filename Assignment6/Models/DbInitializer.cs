using Assignment6.Models;
using System.Linq;

namespace Mission06_LastName.Models
{
    public static class DbInitializer
    {
        public static void Seed(MovieCollectionContext context)
        {
            if (context.Movies.Any()) return;

            context.Movies.AddRange(
                new Movie { Category = "Action", Title = "The Dark Knight", Year = 2008, Director = "Christopher Nolan", Rating = "PG-13", Edited = false },
                new Movie { Category = "Sci-Fi", Title = "Interstellar", Year = 2014, Director = "Christopher Nolan", Rating = "PG-13", Edited = false, Notes = "Masterpiece" },
                new Movie { Category = "Fantasy", Title = "The Lord of the Rings", Year = 2001, Director = "Peter Jackson", Rating = "PG-13", Edited = false }
            );

            context.SaveChanges();
        }
    }
}
