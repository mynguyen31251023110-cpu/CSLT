using System;
using System.Collections.Generic;
using System.Text;
// kiểm tra số chẳn lẽ 
namespace EX_5.EX_5
{
    internal class bai2
    {
        static bool Kiemtrachan(int n)
        {
            return n % 2 == 0;
        } 
        static void Main2 (string[] args)
        {
            int a= int.Parse(Console.ReadLine());
            if (Kiemtrachan(a))
            {
                Console.WriteLine("{0} la so chan",a);
            }
            else
            {
                Console.WriteLine("{0} la so le", a);
            }
        }
    }
}
