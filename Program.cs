using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WithOut_Exception_handling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter first number");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("enter second number");
            int num1 = int.Parse(Console.ReadLine());
            int result = num / num1;
            Console.WriteLine("result is " + result);

        }
    }
}
