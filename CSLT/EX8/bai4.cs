namespace EX8
{
    internal class bai4
    {
        static void Main(string[] args)
        {
            Console.Write("nhap chuoi:");
            string a = Console.ReadLine();
            string result = " ";
            for (int i = a.Length - 1; i >= 0; i--)
            {
                result += a[i];
            }
            Console.WriteLine("dao " + result);
        }
    }
}