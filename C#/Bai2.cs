using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_
{
    public class Bai2
    {
        public void NhapMang(out int[]m , out int n)
        {
            int a, i = 0;
            do
            {
                Console.Write( "\n\t Nhập số phần tử của mảng: ");
                n = Convert.ToInt32( Console.ReadLine() );
                // Nhập số <= 0 --> Phải nhập lại
            } while (n <= 0);

            while (i < n)
            {
                Console.wwirte "\t m[" << i << "] = ";
                cin >> a;
                m[i] = a;
                i++;
            }

        }
    }
}
