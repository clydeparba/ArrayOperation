using System;

namespace OOPConsoleApp
{
    public class StringReverser
    {
        public void PerformStringReversal()
        {
            Console.WriteLine("\nActivity 3: String Reversal");
            Console.Write("Enter a word: ");
            string word = Console.ReadLine();

            string reversed = ReverseString(word);
            Console.WriteLine($"Original: {word}");
            Console.WriteLine($"Reversed: {reversed}");
        }

        private string ReverseString(string input)
        {
            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
    }
}
