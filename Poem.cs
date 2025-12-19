namespace WorkingWithTheFileSystem
{
    public class Poem
    {
         public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Text { get; set; }
        public string Theme { get; set; }

        public override string ToString()
        {
            return $"Назва: {Title}\nАвтор: {Author}\nРік: {Year}\nТема: {Theme}\nТекст:\n{Text}\n";
        }
    }
}