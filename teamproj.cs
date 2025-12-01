using System;

enum Frequency
{
    Weekly,
    Monthly,
    Yearly
}

class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BirthDate { get; set; }

    public Person(string firstName, string lastName, DateTime birthDate)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
    }

    public Person() : this(" ", " ", new DateTime(2000, 1, 1)) { }

    public override string ToString()
    {
        return $"{LastName} {FirstName}, {BirthDate.ToShortDateString()}";
    }

    public string ToShortString()
    {
        return $"{LastName} {FirstName}";
    }
}

class Article
{
    public Person Author { get; set; }
    public string Title { get; set; }
    public double Rating { get; set; }

    public Article(Person author, string title, double rating)
    {
        Author = author;
        Title = title;
        Rating = rating;
    }

    public Article() : this(new Person(), "Статья", 3.0) { }

    public override string ToString()
    {
        return $"{Author.ToShortString()}: \"{Title}\" ({Rating})";
    }
}

class Magazine
{
    public string Title { get; set; }
    public Frequency Frequency { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int Circulation { get; set; }
    public Article[] Articles { get; set; }

    public Magazine(string title, Frequency freq, DateTime date, int circ)
    {
        Title = title;
        Frequency = freq;
        ReleaseDate = date;
        Circulation = circ;
        Articles = new Article[0];
    }

    public Magazine() : this("Журнал", Frequency.Monthly, DateTime.Now, 1000) { }

    public double AvgRating
    {
        get
        {
            if (Articles.Length == 0) return 0;
            double sum = 0;
            foreach (var a in Articles) sum += a.Rating;
            return sum / Articles.Length;
        }
    }

    public bool this[Frequency f] => Frequency == f;

    public void AddArticles(params Article[] newArticles)
    {
        var newArray = new Article[Articles.Length + newArticles.Length];
        Articles.CopyTo(newArray, 0);
        newArticles.CopyTo(newArray, Articles.Length);
        Articles = newArray;
    }

    public override string ToString()
    {
        var result = $"Журнал: {Title}\nПереодичность: {Frequency}\nДата: {ReleaseDate.ToShortDateString()}\nТираж: {Circulation}\n\nСтатьи:\n";

        if (Articles.Length == 0)
            result += "Нет статей";
        else
            foreach (var a in Articles)
                result += $"  {a}\n";

        return result;
    }

    public string ToShortString()
    {
        return $"{Title} ({Frequency}), средний рейтинг: {AvgRating:F2}";
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1");
        var person1 = new Person();
        var person2 = new Person("Иван", "Иванов", new DateTime(1985, 5, 12));
        Console.WriteLine($"Person1 (ToString): {person1.ToString()}");
        Console.WriteLine($"Person1 (ToShortString): {person1.ToShortString()}");
        Console.WriteLine($"Person2 (ToString): {person2.ToString()}");
        Console.WriteLine($"Person2 (ToShortString): {person2.ToShortString()}");
        Console.WriteLine();

        Console.WriteLine("Задание 2");
        var person3 = new Person("Анна", "Сидорова", new DateTime(2000, 3, 15));
        Console.WriteLine($"До изменения: {person3.ToString()}");
        person3.Year = 1999;
        Console.WriteLine($"После изменения: {person3.ToString()}");
        Console.WriteLine();

        Console.WriteLine("Задание 3");
        Frequency freq1 = Frequency.Weekly;
        Frequency freq2 = Frequency.Monthly;
        Frequency freq3 = Frequency.Yearly;
        Console.WriteLine($"Weekly: {freq1}");
        Console.WriteLine($"Monthly: {freq2}");
        Console.WriteLine($"Yearly: {freq3}");
        Console.WriteLine();

        Console.WriteLine("Задание 4");
        var author1 = new Person("Пётр", "Петров", new DateTime(1970, 1, 1));
        var article1 = new Article(author1, "Современные технологии", 8.5);
        Console.WriteLine(article1.ToString());
        Console.WriteLine();

        Console.WriteLine("Задание 5");
        var author2 = new Person("Мария", "Кузнецова", new DateTime(1980, 10, 10));
        var article2 = new Article(author2, "Наука и жизнь", 7.0);
        Console.WriteLine($"До изменения: {article2.ToString()}");
        article2.Title = "Научные открытия";
        article2.Rating = 9.0;
        Console.WriteLine($"После изменения: {article2.ToString()}");
        Console.WriteLine();

    }
}