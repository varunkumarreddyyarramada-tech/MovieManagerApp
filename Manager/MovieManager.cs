using MovieManagerApp.Entities;
using MovieManagerApp.Enums;
using MovieManagerApp.Repositories;

namespace MovieManagerApp.Manager
{
    public class MovieManager
    {
        private readonly Dictionary<Language, IMovieRepository> _repositories;

        public MovieManager(Dictionary<Language, IMovieRepository> repositories)
        {
            _repositories = repositories;

            foreach (var repo in _repositories.Values)
            {
                repo.OnRepositoryChanged += message =>
                    Console.WriteLine($"[Manager Acknowledged] {message}");
            }
        }

        public void AddMovie(Movie movie, Language language)
        {
            _repositories[language].Add(movie);
        }

        public void DeleteMovie(int id, Language language)
        {
            _repositories[language].Delete(id);
        }

        public int GetCount(Language language)
        {
            return _repositories[language].Count();
        }
    }
}
