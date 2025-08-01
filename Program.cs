using System;
using System.Text;

namespace mssa_3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(ReturnEvenNumbers()); 
        }

        static string ReturnEvenNumbers()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 2; i < 100; i += 2) 
            {
                sb.Append(i);
                if (i < 98) // 
                {
                    sb.Append(' ');
                }
            }
            return sb.ToString();
        }
    }
}
        