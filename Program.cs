using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assinment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question1_SumOfTransactions();
            Question2_AverageScore();
            Question3_MostExpensiveItem();
            Question4_CountMaleFemale();
            Question5_ReverseSearchHistory();
            Question6_AdjustMeasurements();
            Question7_SearchBookCode();
            Question8_SecondSmallestGrade();
            Question9_RemoveDuplicateIDs();
            Question10_CommonElements();
        }

        static void Question1_SumOfTransactions()
        {
            int[] transactions = { 200, -150, 340, 500, -100 };
            int sum = 0;
            foreach (int t in transactions)
            {
                sum += t;
            }
            Console.WriteLine("Total Sum: " + sum);
        }

        static void Question2_AverageScore()
        {
            float[] scores = { 85.5f, 90.3f, 78.4f, 88.9f, 92.1f };
            float sum = 0;
            foreach (float score in scores)
            {
                sum += score;
            }
            float average = sum / scores.Length;
            Console.WriteLine("Average Score: " + average);
        }

        static void Question3_MostExpensiveItem()
        {
            int[] prices = { 1500, 2300, 999, 3200, 1750 };
            int max = prices[0];
            foreach (int price in prices)
            {
                if (price > max)
                {
                    max = price;
                }
            }
            Console.WriteLine("Most Expensive Item: " + max);
        }

        static void Question4_CountMaleFemale()
        {
            int[] participantCodes = { 102, 215, 324, 453, 536 };
            int male = 0, female = 0;
            foreach (int code in participantCodes)
            {
                if (code % 2 == 0)
                    male++;
                else
                    female++;
            }
            Console.WriteLine("Males: " + male);
            Console.WriteLine("Females: " + female);
        }

        static void Question5_ReverseSearchHistory()
        {
            int[] searchHistory = { 101, 202, 303, 404, 505 };
            Console.WriteLine("Reversed Search History:");
            for (int i = searchHistory.Length - 1; i >= 0; i--)
            {
                Console.Write(searchHistory[i] + " ");
            }
            Console.WriteLine();
        }

        static void Question6_AdjustMeasurements()
        {
            int[] measurements = { 2, 4, 6, 8 };
            int factor = 3;
            Console.WriteLine("Adjusted Measurements:");
            for (int i = 0; i < measurements.Length; i++)
            {
                measurements[i] *= factor;
                Console.Write(measurements[i] + " ");
            }
            Console.WriteLine();
        }

        static void Question7_SearchBookCode()
        {
            int[] bookCodes = { 101, 203, 304, 405, 506 };
            int searchCode = 304;
            int index = -1;
            for (int i = 0; i < bookCodes.Length; i++)
            {
                if (bookCodes[i] == searchCode)
                {
                    index = i;
                    break;
                }
            }
            if (index != -1)
                Console.WriteLine("Book found at index: " + index);
            else
                Console.WriteLine("Book not found.");
        }

        static void Question8_SecondSmallestGrade()
        {
            int[] grades = { 56, 78, 89, 45, 67 };
            Array.Sort(grades);
            Console.WriteLine("Second Smallest Grade: " + grades[1]);
        }

        static void Question9_RemoveDuplicateIDs()
        {
            int[] ids = { 102, 215, 102, 324, 215 };
            List<int> unique = new List<int>();
            foreach (int id in ids)
            {
                if (!unique.Contains(id))
                {
                    unique.Add(id);
                }
            }
            Console.WriteLine("Unique IDs: " + string.Join(", ", unique));
        }

        static void Question10_CommonElements()
        {
            int[] dataset1 = { 1, 2, 3, 4, 5 };
            int[] dataset2 = { 3, 4, 5, 6, 7 };
            List<int> common = new List<int>();

            foreach (int num1 in dataset1)
            {
                foreach (int num2 in dataset2)
                {
                    if (num1 == num2 && !common.Contains(num1))
                    {
                        common.Add(num1);
                    }
                }
            }

            Console.WriteLine("Common Elements: " + string.Join(", ", common));
        }
    }
}
