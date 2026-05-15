
namespace ex5
{
    internal class bai5
    {
       
        // Hàm kiểm tra số hoàn hảo
        public static bool IsPerfect(int n)
        {
            if (n <= 1) return false;

            int sum = 0;
            for (int i = 1; i < n; i++)
            {
                if (n % i == 0)
                    sum += i;
            }
            return sum == n;
        }

        // In tất cả số hoàn hảo nhỏ hơn 1000
        public static void PrintPerfectNumbers()
        {
            Console.WriteLine("Các số hoàn hảo nhỏ hơn 1000:");
            for (int i = 2; i < 1000; i++)
            {
                if (IsPerfect(i))
                    Console.Write(i + " ");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.Write("Nhập số nguyên: ");
            int number = int.Parse(Console.ReadLine());

            if (IsPerfect(number))
                Console.WriteLine($"{number} là số hoàn hảo.");
            else
                Console.WriteLine($"{number} không phải số hoàn hảo.");

            PrintPerfectNumbers();
        }
    }
}

