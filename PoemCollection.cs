using System.Text.Json;
using System.Text.RegularExpressions;

namespace WorkingWithTheFileSystem
{
    public class PoemCollection
    {
        private List<Poem> poems = new List<Poem>();

    public void AddPoem(Poem poem)
    {
        poems.Add(poem);
    }

    public void RemovePoem(string title)
    {
        poems.RemoveAll(p => p.Title == title);
    }

    public List<Poem> Search(string pattern)
    {
        Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
        return poems.FindAll(p =>
            regex.IsMatch(p.Title) ||
            regex.IsMatch(p.Author) ||
            regex.IsMatch(p.Theme) ||
            regex.IsMatch(p.Text));
    }

    public void SaveToFile(string fileName)
    {
        string json = JsonSerializer.Serialize(poems);
        File.WriteAllText(fileName, json);
    }

    public void LoadFromFile(string fileName)
    {
        if (!File.Exists(fileName)) return;
        string json = File.ReadAllText(fileName);
        poems = JsonSerializer.Deserialize<List<Poem>>(json);
    }

    public void ShowAll()
    {
        foreach (var poem in poems)
        {
            Console.WriteLine(poem);
        }
    }
    }
}