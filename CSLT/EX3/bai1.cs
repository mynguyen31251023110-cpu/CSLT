
class Bai1
{
    static void Main()
    {
        Console.Write("Nhập số thứ nhất: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Nhập phép tính (+, -, *, /): ");
        char op = Console.ReadKey().KeyChar;
        Console.Write("\nNhập số thứ hai: ");
        double b = double.Parse(Console.ReadLine());

        switch (op)
        {
            case '+': Console.WriteLine($"Kết quả: {a + b}"); break;
            case '-': Console.WriteLine($"Kết quả: {a - b}"); break;
            case '*': Console.WriteLine($"Kết quả: {a * b}"); break;
            case '/': Console.WriteLine(b != 0 ? $"Kết quả: {a / b}" : "Không thể chia cho 0"); break;
            default: Console.WriteLine("Phép tính không hợp lệ"); break;
        }
    }
}

// 2 bài 2 
class Bai2
{
    static void Main()
    {
        Console.WriteLine("y \t x = y^2 + 2y + 1");
        for (int y = -5; y <= 5; y++)
        {
            int x = y * y + 2 * y + 1;
            Console.WriteLine($"{y} \t {x}");
        }
    }
}
// bài 3
class Bai3
{
    static void Main()
    {
        Console.Write("Nhập khoảng cách (mét): ");
        float distance = float.Parse(Console.ReadLine());
        Console.Write("Giờ: ");
        float h = float.Parse(Console.ReadLine());
        Console.Write("Phút: ");
        float m = float.Parse(Console.ReadLine());
        Console.Write("Giây: ");
        float s = float.Parse(Console.ReadLine());

        float totalHours = h + (m / 60.0f) + (s / 3600.0f);
        float kmph = (distance / 1000.0f) / totalHours;
        float miph = kmph / 1.609f;

        Console.WriteLine($"Vận tốc: {kmph} km/h");
        Console.WriteLine($"Vận tốc: {miph} miles/h");
    }
}

// bài 4 
class Bai4
{
    static void Main()
    {
        Console.Write("Nhập bán kính r: ");
        double r = double.Parse(Console.ReadLine());
        double pi = Math.PI;

        double surface = 4 * pi * Math.Pow(r, 2);
        double volume = (4.0 / 3.0) * pi * Math.Pow(r, 3);

        Console.WriteLine($"Diện tích bề mặt: {surface:F2}");
        Console.WriteLine($"Thể tích: {volume:F2}");
    }
}
// bài 5 
class Bai5
{
    static void Main()
    {
        Console.Write("Nhập một ký tự: ");
        char ch = Console.ReadKey().KeyChar;
        Console.WriteLine();

        if (char.IsDigit(ch))
        {
            Console.WriteLine("Đây là một chữ số.");
        }
        else if ("aeiouAEIOU".Contains(ch))
        {
            Console.WriteLine("Đây là một nguyên âm.");
        }
        else
        {
            Console.WriteLine("Đây là ký hiệu khác.");
        }
    }
}