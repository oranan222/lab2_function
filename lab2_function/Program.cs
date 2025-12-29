using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_function
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] inputNumbers = new int[100];
            int count = 0;

            Console.WriteLine("กรอกตัวเลข (พิมพ์ q หรือ Q เพื่อจบ)");

            while (true)
            {
                Console.Write("Input: ");
                string inputA = Console.ReadLine();

                if (inputA == "q" || inputA == "Q")
                {
                    break;
                }

                if (int.TryParse(inputA, out int a))
                {
                    inputNumbers[count] = a;
                    count++;
                }
                else
                {
                    Console.WriteLine("กรุณากรอกตัวเลขเท่านั้น");
                }
            }

            int[] data = inputNumbers.Take(count).ToArray();

            Console.WriteLine($"ค่าเฉลี่ย: {Mean(data):0.00}");
            Console.WriteLine($"ค่าสูงสุด: {Max(data)}");
            Console.WriteLine($"ค่าต่ำสุด: {Min(data)}");
            Console.WriteLine($"ค่ากลางข้อมูล: {Median(data)}");

            Console.WriteLine("เรียงลำดับจากมากไปน้อย: " +
                string.Join(", ", SortDesc(data)));

            Console.WriteLine("เรียงลำดับจากน้อยไปมาก: " +
                string.Join(", ", SortAsc(data)));
        }

        static double Mean(int[] arr)
        {
            return arr.Average();
        }

        static int Max(int[] arr)
        {
            return arr.Max();
        }

        static int Min(int[] arr)
        {
            return arr.Min();
        }

        static double Median(int[] arr)
        {
            var sorted = arr.OrderBy(x => x).ToArray();
            int mid = sorted.Length / 2;

            if (sorted.Length % 2 == 0)
                return (sorted[mid - 1] + sorted[mid]) / 2.0;
            else
                return sorted[mid];
        }

        static int[] SortAsc(int[] arr)
        {
            return arr.OrderBy(x => x).ToArray();
        }

        static int[] SortDesc(int[] arr)
        {
            return arr.OrderByDescending(x => x).ToArray();
        }
    }
    //น.ส.อรณัญช์ ไกรอ่ำ 683450197-1
}
