namespace C_lesson12
{
    public class Film
    {
        private string title;
        private string studio;
        private string genre;
        private int duration;
        private int year;

        public Film(string title, string studio, string genre, int duration, int year)
        {
            this.title = title;
            this.studio = studio;
            this.genre = genre;
            this.duration = duration;
            this.year = year;
        }

        public string Title
        {
            get => title;
            set => title = value;
        }

        public string Studio
        {
            get => studio;
            set => studio = value;
        }

        public string Genre
        {
            get => genre;
            set => genre = value;
        }

        public int Duration
        {
            get => duration;
            set
            {
                if (value > 0) duration = value;
            }
        }

        public int Year
        {
            get => year;
            set
            {
                if (value >= 1900 && value <= DateTime.Now.Year)
                    year = value;
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Studio: {studio}");
            Console.WriteLine($"Genre: {genre}");
            Console.WriteLine($"Duration: {duration} min");
            Console.WriteLine($"Year: {year}");
        }

        ~Film()
        {
            Console.WriteLine($"Destructor called for: {title}");
        }
    }

    class Program
    {
        static void Main()
        {
            CreateAndDestroy();

            Console.WriteLine("Forcing garbage collection...");
            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("Destructor should have been called above.");
        }

        static void CreateAndDestroy()
        {
            Film f = new Film("Avatar", "20th Century Fox", "Fantasy", 162, 2009);
            Console.WriteLine("Object created inside CreateAndDestroy().");
        }
    }
}
