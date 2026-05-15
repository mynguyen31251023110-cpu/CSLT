
namespace ex5
{
    internal class bai4
    {
       
        // Hàm kiểm tra số nguyên tố
        public static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            for (int i = 3; i <= Math.Sqrt(n); i += 2)
            {
                if (n % i == 0) return false;
            }
            return true;
        }

        // Liệt kê tất cả số nguyên tố nhỏ hơn N
        public static void ListPrimesLessThanN(int N)
        {
            Console.WriteLine($"Các số nguyên tố nhỏ hơn {N}:");
            for (int i = 2; i < N; i++)
            {
                if (IsPrime(i))
                    Console.Write(i + " ");
            }
            Console.WriteLine();
        }

        // Liệt kê N số nguyên tố đầu tiên
        public static void ListFirstNPrimes(int N)
        {
            Console.WriteLine($"{N} số nguyên tố đầu tiên:");
            int count = 0, num = 2;
            while (count < N)
            {
                if (IsPrime(num))
                {
                    Console.Write(num + " ");
                    count++;
                }
                num++;
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.Write("Nhập số N: ");
            int N = int.Parse(Console.ReadLine());

            // Yêu cầu 1: tất cả số nguyên tố nhỏ hơn 1000
            ListPrimesLessThanN(1000);

            // Yêu cầu 2: N số nguyên tố đầu tiên
            ListFirstNPrimes(N);
        }
    }
}

