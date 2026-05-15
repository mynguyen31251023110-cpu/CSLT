
namespace ex5
{
    internal class bai6
    {
        // Hàm kiểm tra pangram
        public static bool IsPangram(string input)
        {
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            input = input.ToLower();

            foreach (char c in alphabet)
            {
                if (!input.Contains(c))
                    return false;
            }
            return true;
        }

        static void Main(string[] args)
        {
            Console.Write("Nhập chuỗi: ");
            string text = Console.ReadLine();

            if (IsPangram(text))
                Console.WriteLine("Chuỗi này là pangram.");
            else
                Console.WriteLine("Chuỗi này KHÔNG phải pangram.");
        }
    }
}

