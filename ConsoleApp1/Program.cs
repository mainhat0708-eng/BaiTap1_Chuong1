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
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.WriteLine("Nhập số nguyên thứ nhất  ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số nguyên thứ hai  ");
            int b = Convert.ToInt32(Console.ReadLine());
             int ketqua = Convert.ToInt32(Console.ReadLine());   
        }
    }
}
