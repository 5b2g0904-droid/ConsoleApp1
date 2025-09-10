using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int n = 9;
            for (int i=1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    Console.Write($"{i}*{j}={i * j}  ");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}
