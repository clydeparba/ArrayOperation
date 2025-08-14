using System;

namespace OOPConsoleApp
{
    public class SentenceAnalyzer
    {
        public void AnalyzeSentence()
        {
            Console.WriteLine("\nActivity 4: Sentence Split and Count");
            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            int wordCount = CountWords(sentence);
            Console.WriteLine($"Word count: {wordCount}");
        }

        private int CountWords(string sentence)
        {
            string[] words = sentence.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }
    }
}
