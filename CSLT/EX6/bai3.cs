
namespace ex5
{
    internal class bai3
    {
        // Hàm kiểm tra số nguyên tố
        public static bool IsPrime(int n)
        {
            if (n <= 1) return false; // loại bỏ số <= 1
            if (n == 2) return true;  // 2 là số nguyên tố
            if (n % 2 == 0) return false; // loại bỏ số chẵn > 2

            // kiểm tra các ước từ 3 đến sqrt(n)
            for (int i = 3; i <= Math.Sqrt(n); i += 2)
            {
                if (n % i == 0) return false;
            }
            return true;
        }

        static void Main(string[] args)
        {
            Console.Write("Nhập số nguyên: ");
            int number = int.Parse(Console.ReadLine());

            if (IsPrime(number))
                Console.WriteLine($"{number} là số nguyên tố.");
            else
                Console.WriteLine($"{number} không phải số nguyên tố.");
        }
    }
}

