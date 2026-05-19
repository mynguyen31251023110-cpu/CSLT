using System;
using System.Collections.Generic;
using System.Text;
// Tính giai thừa của một số 
namespace EX_5.EX_5
{
    internal class bai4
    {
        static long TinhGiaiThua(int n)
        {
            long ketqua = 1;
            for (int i =1; i<=n;i++)
            {
                ketqua *= i;
            }
            return ketqua;
        }
        static void Main4 ()
        {
            Console.Write("Nhap so n:");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("Giai thua cua {0} là {1} ", n , TinhGiaiThua(n));
        }
    }
}
