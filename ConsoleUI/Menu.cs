using MovieManagerApp.Entities;
using MovieManagerApp.Enums;
using MovieManagerApp.Manager;

namespace MovieManagerApp.ConsoleUI
{
    public class Menu
    {
        private readonly Dictionary<int, Action> _commands = new();

        public Menu(MovieManager manager)
        {
            _commands[1] = () => AddMovie(manager);
            _commands[2] = () => DeleteMovie(manager);
            _commands[3] = () => GetCount(manager);
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n1. Add Movie\n2. Delete Movie\n3. Get Count\n0. Exit");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 0)
                    break;
                if (_commands.ContainsKey(choice))
                    _commands[choice].Invoke();
            }
        }

        private static Language ReadLanguage()
        {
            Console.WriteLine("Select Language: 1-English 2-Telugu 3-Hindi");
            return (Language)int.Parse(Console.ReadLine());
        }

        private static void AddMovie(MovieManager manager)
        {
            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Title: ");
            string title = Console.ReadLine();
            Console.Write("Year: ");
            int year = int.Parse(Console.ReadLine());

            Language lang = ReadLanguage();

            manager.AddMovie(
                new Movie
                {
                    Id = id,
                    Title = title,
                    ReleaseYear = year,
                    Language = lang.ToString(),
                },
                lang
            );
        }

        private static void DeleteMovie(MovieManager manager)
        {
            Console.Write("Movie Id: ");
            int id = int.Parse(Console.ReadLine());
            Language lang = ReadLanguage();
            manager.DeleteMovie(id, lang);
        }

        private static void GetCount(MovieManager manager)
        {
            Language lang = ReadLanguage();
            Console.WriteLine($"Total movies: {manager.GetCount(lang)}");
        }
    }
}
