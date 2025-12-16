using MovieManagerApp.Entities;

namespace MovieManagerApp.Repositories
{
    public interface IMovieRepository
    {
        event Action<string> OnRepositoryChanged;

        void Add(Movie movie);
        void Delete(int id);
        int Count();
    }
}
