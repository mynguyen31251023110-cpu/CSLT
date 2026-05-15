using System;

namespace ex5
{
    internal class bai2
    {
        // Hàm tính giai thừa
        public static long Factorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Số phải là số nguyên không âm.");
            }

            long result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        static void Main(string[] args)
        {
            try
            {
                Console.Write("Nhập số nguyên không âm: ");
                string input = Console.ReadLine();
                if (!int.TryParse(input, out int number))
                {
                    Console.WriteLine("Giá trị nhập không phải là số nguyên hợp lệ.");
                    return;
                }

                if (number < 0)
                {
                    Console.WriteLine("Vui lòng nhập số nguyên không âm.");
                    return;
                }

                long fact = Factorial(number);
                Console.WriteLine($"{number}! = {fact}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Số quá lớn gây tràn khi tính giai thừa.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception)
            {
                Console.WriteLine("Đã xảy ra lỗi không xác định.");
            }
        }
    }
}