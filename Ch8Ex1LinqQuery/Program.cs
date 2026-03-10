namespace Ch8Ex1LinqQuery
{
    class famousPeople
    {
        public string Name { get; set; }
        public int? BirthYear { get; set; } = null;
        public int? DeathYear { get; set; } = null;
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            IList<famousPeople> stemPeople = new List<famousPeople>()
            {
             new famousPeople() { Name = "Michael Faraday", BirthYear = 1791, DeathYear = 1867 },
             new famousPeople() { Name = "James Clerk Maxwell", BirthYear = 1831, DeathYear = 1879 },
             new famousPeople() { Name = "Marie Skłodowska Curie", BirthYear = 1867, DeathYear = 1934 },
             new famousPeople() { Name = "Katherine Johnson", BirthYear = 1918, DeathYear = 2020 },
             new famousPeople() { Name = "Jane C. Wright", BirthYear = 1919, DeathYear = 2013 },
             new famousPeople() { Name = "Tu YouYou", BirthYear = 1930 },
             new famousPeople() { Name = "Françoise Barré-Sinoussi", BirthYear = 1947 },
             new famousPeople() { Name = "Lydia Villa-Komaroff", BirthYear = 1947 },
             new famousPeople() { Name = "Mae C. Jemison", BirthYear = 1956 },
             new famousPeople() { Name = "Stephen Hawking", BirthYear = 1942, DeathYear = 2018 },
             new famousPeople() { Name = "Tim Berners-Lee", BirthYear = 1955 },
             new famousPeople() { Name = "Terence Tao", BirthYear = 1975 },
             new famousPeople() { Name = "Florence Nightingale", BirthYear = 1820, DeathYear = 1910 },
             new famousPeople() { Name = "George Washington Carver", DeathYear = 1943 },
             new famousPeople() { Name = "Frances Allen", BirthYear = 1932, DeathYear = 2020 },
             new famousPeople() { Name = "Bill Gates", BirthYear = 1955 }
            };

            Console.ForegroundColor = ConsoleColor.Green;
            //BORN AFTER 1900
            var bdAfter =
                from person in stemPeople
                where person.BirthYear > 1900
                select person;
            Console.WriteLine($"Famous people born after 1900: ");
            foreach (var person in bdAfter)
            {
                Console.WriteLine("- " + person.Name);
            }
            Console.WriteLine();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            //PEOPLE WHO HAVE TWO LOWERCASE L'S IN THEIR NAME
            var twoLL =
                from person in stemPeople
                where person.Name.Contains("ll")
                select person;
            Console.WriteLine($"Famous people with two lowercase L's in their name: ");
            foreach (var person in twoLL)
            {
                Console.WriteLine("- " + person.Name);
            }
            Console.WriteLine();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            //COUNT THE NUMBER OF PEOPLE WITH BDAYS AFTER 1950
            var countAfter1950 =
                from person in stemPeople
                where person.BirthYear > 1950
                select person;
                Console.WriteLine($"Number of famous people born after 1950: {countAfter1950.Count()}");
            Console.WriteLine();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Blue;
            //RETRIEVE PEOPLE WITH BIRTH YEARS BETWEEN 1920 AND 2000 - DISPLAY NAMES AND DISPLAY COUNT
            var between =
                from person in stemPeople
                where person.BirthYear > 1920 && person.BirthYear < 2000
                select person;
            Console.WriteLine($"Famous people born between 1920 and 2000: ");
            foreach (var person in between)
            {
                               Console.WriteLine("- " + person.Name);
            }
            Console.WriteLine();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            //COUNT
            Console.WriteLine($"Number of famous people born between 1920 and 2000: {between.Count()}");
            Console.WriteLine();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            //SORT THE LIST BY BIRTH YEAR IN ASCENDING ORDER
            var sorted =
                from person in stemPeople
                orderby person.BirthYear ascending
                select person;
                        Console.WriteLine($"Famous people sorted by birth year (ascending): ");
            foreach (var person in sorted)
            {
                Console.WriteLine("- " + person.Name + " (Born: " + (person.BirthYear).ToString() + ")");
            }
            Console.WriteLine();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            //RETRIEVE PEOPLE WITH A DEATH YEAR AFTER 1960 AND BEFORE 2015 SORT BY NAME ASCENDING
            var deathBetween =
                from person in stemPeople
                where person.DeathYear > 1960 && person.DeathYear < 2015
                orderby person.Name ascending
                select person;
            Console.WriteLine($"Famous people who died between 1960 and 2015: ");
            foreach (var person in deathBetween)
            {
                Console.WriteLine("- " + person.Name + " (Died: " + (person.DeathYear).ToString() + ")");
            }
            Console.WriteLine();
            Console.ReadLine();
        }
    }
}
