// Write a C# Sharp program to separate individual characters from a string.

namespace EX8
{
    internal class bai3
    {
        static void Main(string[] args)
        {
            Console.WriteLine("nhap ki tu:");
            string c = Console.ReadLine();
            foreach (char a in c)
            {
                Console.Write(a + " ");
            }
        }

    }
}
