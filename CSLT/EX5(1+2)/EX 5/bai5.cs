using System;
using System.Collections.Generic;
using System.Text;
// đảo ngược chuỗi kí tự 
namespace EX_5.EX_5
{
    internal class bai5
    {
        static string Daonguocchuoi(string input)
        {
            char[] arr = input.ToCharArray();
                Array.Reverse(arr);
            return new string(arr);   // trả về chuỗi đã đảo 

        }
        static void Main ()
        {
            Console.Write("Nhapchuoi:");
            string s = Console.ReadLine();
            Console.WriteLine("Chuoi dao nguoc: {0} ", Daonguocchuoi(s));
        }
    }
}
