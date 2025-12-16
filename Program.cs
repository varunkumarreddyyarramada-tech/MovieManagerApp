using MovieManagerApp.ConsoleUI;
using MovieManagerApp.Enums;
using MovieManagerApp.Manager;
using MovieManagerApp.Repositories;

class Program
{
    static void Main()
    {
        var repositories = new Dictionary<Language, IMovieRepository>
        {
            { Language.English, new EnglishMovieRepository() },
            { Language.Telugu, new TeluguMovieRepository() },
            { Language.Hindi, new HindiMovieRepository() },
        };

        var manager = new MovieManager(repositories);
        var menu = new Menu(manager);
        menu.Show();
    }
}
