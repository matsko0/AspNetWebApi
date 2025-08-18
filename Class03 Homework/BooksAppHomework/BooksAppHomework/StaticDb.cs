using BooksAppHomework.Models;

namespace BooksAppHomework
{
    public static class StaticDb
    {
        public static List<Book> Books { get; } = new List<Book>
        {
            new Book { Author = "George Orwell", Title = "1984" },
            new Book { Author = "Aldous Huxley", Title = "Brave New World" },
            new Book { Author = "Ray Bradbury", Title = "Fahrenheit 451" },
            new Book { Author = "Isaac Asimov", Title = "Foundation" },
            new Book { Author = "Arthur C. Clarke", Title = "2001: A Space Odyssey" },
            new Book { Author = "Frank Herbert", Title = "Dune" },
            new Book { Author = "Philip K. Dick", Title = "Do Androids Dream of Electric Sheep?" },
            new Book { Author = "H.G. Wells", Title = "The Time Machine" },
            new Book { Author = "Jules Verne", Title = "Twenty Thousand Leagues Under the Sea" },
            new Book { Author = "Margaret Atwood", Title = "The Handmaid's Tale" }
        };
    }
}
