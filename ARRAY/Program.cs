using System;

namespace OOPConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Activity 1
            ArrayManipulator arrayManipulator = new ArrayManipulator();
            arrayManipulator.PerformArrayManipulation();

            // Activity 2
            LinearSearcher searcher = new LinearSearcher();
            searcher.TestLinearSearch();

            // Activity 3
            StringReverser reverser = new StringReverser();
            reverser.PerformStringReversal();

            // Activity 4
            SentenceAnalyzer analyzer = new SentenceAnalyzer();
            analyzer.AnalyzeSentence();

            Console.WriteLine("\nAll activities completed. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
