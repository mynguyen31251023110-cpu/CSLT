using System;
using System.Collections.Generic;
using System.Text;
// tính tổng 2 số nguyên 
namespace EX_5.EX_5
{
    internal class bai1
    {
        static int TinhTong(int a, int b)
        {
            return a + b;
        }
        static void Main1(string[] args)
        {
            int so1 = 11;
            int so2 = 7;
            int ketqua = TinhTong(so1, so2);
            Console.WriteLine("Tong cua {0} và {1} là : {2}" ,so1 , so2, ketqua);
        }
    }
}
