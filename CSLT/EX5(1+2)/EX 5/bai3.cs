// Tìm số lớn nhất trong 3 số 
namespace EX_5.EX_5
{
    internal class bai3
    {
        static int TimMax(int a, int b, int c)
        {
            int max;
            if (a >= b && a >= c)
                max = a;
            else if (b >= a && b >= c)
                max = b;
            else
                max = c;
            return max;
        }
        static void Main3()
        {
            Console.WriteLine("So lon nhat:" + TimMax(7, 9, 4));
        }
    }
}
