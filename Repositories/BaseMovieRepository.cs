using MovieManagerApp.Entities;

namespace MovieManagerApp.Repositories
{
    public abstract class BaseMovieRepository : IMovieRepository
    {
        protected readonly Dictionary<int, Movie> _movies = new();

        public event Action<string> OnRepositoryChanged;

        public virtual void Add(Movie movie)
        {
            _movies[movie.Id] = movie;
            OnRepositoryChanged?.Invoke($"Movie added: {movie.Title}");
        }

        public virtual void Delete(int id)
        {
            if (_movies.Remove(id))
                OnRepositoryChanged?.Invoke($"Movie deleted with ID: {id}");
        }

        public int Count() => _movies.Count;
    }
}
