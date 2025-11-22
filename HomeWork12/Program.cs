using System;
using System.Text;

namespace Project
{
    class Program
    {
        static string Elem(int[] arr)
        {
            StringBuilder line = new StringBuilder();
            
            for(int i = 0; i < arr.Length; ++i)
            {
                line.Append(arr[i]);

                if (i != arr.Length - 1)
                {
                    line.Append(",");
                }
            }
            string str = line.ToString();

            return str;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of arr:");
            int n = int.Parse(Console.ReadLine());

            int[] arr = new int[n];

            for(int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"arr[{i}] =");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine(string.Join(" ", arr));

            string str = Elem(arr);
            Console.WriteLine(str);

        }
    }
}
