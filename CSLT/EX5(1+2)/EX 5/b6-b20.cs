using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace EX_5.EX_5
{
    internal class b6
    {
        // kt số nguyên tố 
        static bool Kiemtranguyento(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;

            }
            return true;
        }
        static void Main()
        {
            Console.Write("Nhap so:");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("la so nguyen to {0}", Kiemtranguyento(n));
        }
    }
    internal class b7
    {

        // In dãy Fibonacci 
        static void InFibonacci(int n)
        {
            int a = 0, b = 1;
            for (int i = 0; i < n; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
        }
        static void Main()
        {
            Console.Write("Nhap n: ");
            int n = int.Parse(Console.ReadLine());
            InFibonacci(n);


        }
    }
    internal class b8
    // đếm số lượng nguyên âm trong chuỗi 
    {
        static int Demnguyenam(string s)
        {
            int count = 0;
            string vowels = "aeiouAEIOU";
            foreach (char c in s)
            {
                if (vowels.Contains(c)) count++;
            }
            return count;
        }
        static void Main()
        {
            Console.Write("Nhap chuoi: ");
            string s = Console.ReadLine();
            Console.WriteLine("So nguyen am: {0}", Demnguyenam(s));
        }
    }
    internal class b9
    // tính lũy thừa  
    {
        static double Tinhluythua(double x, double y)
        {
            double ketqua = 1;
            for (int i = 0; i < y; i++)
            {
                ketqua *= x;
            }
            return ketqua;
        }
        static void Main(string[] args)
        {
            double x = int.Parse(Console.ReadLine());
            int y = int.Parse(Console.ReadLine());
            double kq = Tinhluythua(x, y);
            Console.WriteLine($"{x}^{y}={kq}");
        }
    }
    internal class b10
    // Tính điểm trung bình 
    {
        static double Tinhdiemtb(int[] arr)
        {
            int Tong = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                Tong += arr[i];
            }
            return (double)Tong / arr.Length;
        }
        static void Main(string[] args)
        {
            int[] arr = { 8, 7, 9, 5 };
            double kq = Tinhdiemtb(arr);
            Console.WriteLine("Diem trung binh = " + kq);
        }
    }
    internal class b11
    {
        static bool Kiểmtrachuỗiđốixứng(string s)
        {
            for (int i = 0; i < s.Length / 2; i++)
            {
                if (s[i] != s[s.Length - 1 - i])
                {
                    return false; // nếu có ký tự không khớp thì không đối xứng
                }
            }
            return true; // nếu tất cả ký tự đều khớp thì đối xứng
        }

        static void Main(string[] args)
        {
            Console.Write("Nhập chuỗi cần kiểm tra: ");
            string s = Console.ReadLine(); // nhập chuỗi từ bàn phím

            bool kq = Kiểmtrachuỗiđốixứng(s);
            if (kq)
                Console.WriteLine($"\"{s}\" là chuỗi đối xứng.");
            else
                Console.WriteLine($"\"{s}\" không phải là chuỗi đối xứng ");
        }
    }
    // CHUYỂN ĐỔI NHIỆT ĐỘ 
    internal class b12
    {
        static double CelsiusToFahrenheit(double c)
        {
            return (c * 9 / 5) + 32;
        }
        static void Main(string[] args)
        {
            Console.Write("Nhập nhiệt đp+ộ (C)");
            double c = double.Parse(Console.ReadLine());
            double f = CelsiusToFahrenheit(c);
            Console.WriteLine($"{c}C={f}F");
        }
    }

    // TÌM GIÁ TRỊ NHỎ NHẤT TRONG MẢNG 
    internal class b13
    {
        static int TimMin(int[] arr)
        {
            int min = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                }
            }
            return min;
        }
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);
            int kq = TimMin(arr);
            Console.WriteLine("Gia tri nho nhat " + kq);
        }
    }

    // TÍNH TỔNG CỦA SỐ NGUYÊN 
    internal class b14
    {
        static int TongCacChuSo(int n)
        {
            int Tong = 0;
            while (n > 0)
            {
                Tong += n % 10;
                n /= 10;
            }
            return Tong;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Nhập các số nguyên:");
            int n = int.Parse(Console.ReadLine());
            int kq = TongCacChuSo(n);
            Console.WriteLine("Tổng các phần tử trong mảng = " + kq);
        }
    }

    // Sắp xếp mảng tăng dần 
    internal class b15
    {
        static void SapXepMang(int[] arr)
        {
            Array.Sort(arr); // dùng hàm có sẵn để sắp xếp tăng dần

            Console.WriteLine("Mảng sau khi sắp xếp tăng dần:");
            foreach (int x in arr)
            {
                Console.Write(x + " ");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Nhập các số cách nhau bằng khoảng trắng:");
            string input = Console.ReadLine();
            int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);
            SapXepMang(arr);
        }
    }

    //XÓA KÍ TỰ 
    internal class b16
    {
        static string XoaTrungLap(string s)
        {
            StringBuilder result = new StringBuilder();
            HashSet<char> seen = new HashSet<char>();

            foreach (char c in s)
            {
                if (!seen.Contains(c))
                {
                    seen.Add(c);
                    result.Append(c);
                }
            }
            return result.ToString();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ban dau: " + XoaTrungLap("heeloo"));
        }
    }

    //UCLN
    internal class b17
    {
        static int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("UCLN: " + UCLN(12, 18));

        }

    }

    // CHUYỂN THẬP PHÂN SANG NHỊ PHÂN 
    internal class b18
    {
        static string DecimalToBinary(int n)
        {
            return Convert.ToString(n, 2);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Bài 18: " + DecimalToBinary(10));
        }
    }

    //KIỂM TRA NĂM NHUẬN 
    internal class b19
    {
        static bool KiemTraNamNhuan(int year)
        {
            return (year % 400 == 0) || (year % 4 == 0 && year % 100 != 0);
        }

        // Bài 20: Đếm số từ trong câu
        public static int DemSoTu(string sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence)) return 0;
            return sentence.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Bài 19 (2024): " + KiemTraNamNhuan(2024));
            Console.WriteLine("Bài 19 (2026): " + KiemTraNamNhuan(2026));
        }

    }

    // ĐẾM SỐ TỪ TRONG CÂU 
    internal class b20
    {
        static int DemSoTu(string sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence)) return 0;
            return sentence.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("so ki tu " + DemSoTu("Học lập trình C# rất thú vị"));
        }
    }


}













