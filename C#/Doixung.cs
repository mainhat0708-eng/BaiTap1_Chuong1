using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_
{
    public class Nghichdao
    {
        public static int USCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (a != b)
            {
                if (a > b)
                    a = a - b;
                else
                    b = b - a;
            }
            return a;   // return b;
        }

        public static int Reverse(int n)
        {
            int a = 0;
            n = Math.Abs(n);  // lấy trị tuyệt đối để bỏ dấu âm

            while (n > 0)
            {
                a = a * 10;      // dịch các chữ số đã có sang trái
                a = a + n % 10;  // cộng thêm chữ số cuối của n
                n = n / 10;      // bỏ chữ số cuối
            }

            return a;
        }
        public static bool Symmetry(int m)
        {
            // nếu muốn số âm KHÔNG được coi là đối xứng
            if (m < 0) return false;

            int songuoc = Reverse(m);
            return songuoc == m;
        }

        public static void swap(ref int a1, ref int b1)
        {
            int t = a1;
            a1 = b1;
            b1 = t;  
        }
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Nhập số nguyên thứ nhất  ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhập số nguyên thứ hai  ");
            int b = Convert.ToInt32(Console.ReadLine());
            int ketqua = Nghichdao.USCLN(a, b);
            Console.WriteLine("Ước Chung Lớn nhất của 2 số nguyên là  " + ketqua);

            Console.Write("Nhập số cần nghịch đảo: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int kqua = Nghichdao.Reverse(n);
            Console.WriteLine("Số đã nghịch đảo là: " + kqua);

            Console.Write("Nhập số cần kiểm tra đối xứng: ");
            int m = Convert.ToInt32(Console.ReadLine());
            bool doiXung = Nghichdao.Symmetry(m);

            if (doiXung)
                Console.WriteLine(m + " là số đối xứng.");
            else
                Console.WriteLine(m + " không phải là số đối xứng.");

            Console.Write("Nhập số a: ");
            int a1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhập số b: ");
            int b1 = Convert.ToInt32(Console.ReadLine());
            swap(ref a1, ref b1);
            Console.Write($"Sau khi hoán đổi: x = {a1}, y = {b1}");
        }

    }

}

