using System.Collections.Generic;
using System.IO;

namespace KelimeEzberleme
{
    public static class DictionaryLoader
    {
        public static List<Word> LoadWords(string filePath)
        {
            var words = new List<Word>();
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split('\t');
                if (parts.Length == 2)
                {
                    words.Add(new Word(parts[0], parts[1]));
                }
            }
            return words;
        }
    }
}