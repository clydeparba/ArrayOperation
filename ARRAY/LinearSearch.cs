using System;

namespace OOPConsoleApp
{
    public class LinearSearcher
    {
        public void TestLinearSearch()
        {
            Console.WriteLine("\nActivity 2: Linear Search");

            int[] array = { 10, 20, 30, 40, 50 };
            Console.Write("Enter number to search: ");
            int target = int.Parse(Console.ReadLine());

            int index = Search(array, target);
            if (index != -1)
                Console.WriteLine($"Number found at index {index}");
            else
                Console.WriteLine("Number not found.");
        }

        public int Search(int[] array, int target)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target)
                    return i;
            }
            return -1;
        }
    }
}
