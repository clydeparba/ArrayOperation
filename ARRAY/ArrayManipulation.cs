using System;

namespace OOPConsoleApp
{
    public class ArrayManipulator
    {
        public void PerformArrayManipulation()
        {
            Console.WriteLine("Activity 1: Array Manipulation");

            int[] numbers = { 12, 45, 7, 22, 89 };

            int max = FindLargest(numbers);
            Console.WriteLine($"Largest number: {max}");

            Console.Write("Reversed array: ");
            ReverseArray(numbers);
        }

        private int FindLargest(int[] array)
        {
            int max = array[0];
            foreach (int num in array)
            {
                if (num > max)
                    max = num;
            }
            return max;
        }

        private void ReverseArray(int[] array)
        {
            for (int i = array.Length - 1; i >= 0; i--)
            {
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
