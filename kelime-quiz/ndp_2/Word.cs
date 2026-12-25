namespace KelimeEzberleme
{
    public class Word
    {
        public string English { get; set; }
        public string Turkish { get; set; }

        public Word(string english, string turkish)
        {
            English = english;
            Turkish = turkish;
        }
    }
}