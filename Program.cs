namespace WorkingWithTheFileSystem;

class Program
{
    static void Main(string[] args)
    {
        PoemCollection collection = new PoemCollection();

        collection.AddPoem(new Poem
        {
            Title = "Заповіт",
            Author = "Тарас Шевченко",
            Year = 1845,
            Theme = "Патріотизм",
            Text = "Як умру, то поховайте..."
        });

        Console.WriteLine("Пошук (регулярний вираз):");
        var results = collection.Search("Шевченко");

        foreach (var poem in results)
            Console.WriteLine(poem);

        collection.SaveToFile("poems.json");

        Console.WriteLine("Колекцію збережено у файл.");
    }
}
