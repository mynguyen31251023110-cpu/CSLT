//1.to calculate the average value of array elements.
//2.to test if an array contains a specific value.
//4.to remove a specific element from an array.
//5.to find the maximum and minimum value of an array.
//6.to reverse an array of integer values.
//7.to find duplicate values in an array of values.
//8.to remove duplicate elements from an array


internal class B1_B10
{
    public static double CalculateAverage(int[] arr)
    {
        return arr.Average();
    }
    public static void Main(string[] args)
    {
        int[] arr = { 1, 2, 3, 4, 5 };
        double average = CalculateAverage(arr);
        Console.WriteLine("Average: " + average);
    }
}

internal class B2
{
    public static bool ContainsValue(int[] arr, int value)
    {
        return arr.Contains(value);
    }

    public static void Main(string[] args)
    {
        int[] arr = { 1, 2, 3, 4, 5 };
        Console.WriteLine("Nhap so bat ki ");
        // Kiểm tra xem mảng có chứa số k
        int number = int.Parse(Console.ReadLine());
        bool result = ContainsValue(arr, number);
        Console.WriteLine("Contains ? " + number + "?" + result);
    }
}

internal class B3
{

    // Hàm tìm chỉ số của phần tử trong mảng (thủ công)
    public static int FindIndex(int[] arr, int value)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == value)
            {
                return i; // trả về vị trí khi tìm thấy
            }
        }
        return -1; // nếu không tìm thấy
    }

    public static void Main(string[] args)
    {
        int[] arr = { 10, 20, 30, 40, 50 };

        Console.Write("Nhập một số cần tìm: ");
        int number = int.Parse(Console.ReadLine()); // nhập số từ bàn phím

        int index = FindIndex(arr, number);

        if (index != -1)
        {
            Console.WriteLine("Phần tử " + number + " nằm ở vị trí: " + index);
        }
        else
        {
            Console.WriteLine("Không tìm thấy phần tử " + number + " trong mảng.");
        }
    }
}


internal class B4
{
    public static int[] RemoveElement(int[] arr, int value)
    {
        List<int> list = new List<int>(arr);
        list.Remove(value); // xóa phần tử đầu tiên tìm thấy
        return list.ToArray();
    }

    public static void Main(string[] args)
    {
        int[] arr = { 1, 2, 3, 4, 5 };

        Console.Write("Nhập số cần xóa: ");
        int number = int.Parse(Console.ReadLine());

        int[] newArr = RemoveElement(arr, number);

        Console.WriteLine("Mảng sau khi xóa: " + string.Join(", ", newArr));
    }
}

internal class B5
{
    public static int FindMax(int[] arr)
    {
        return arr.Max();
    }
    public static int FindMin(int[] arr)
    {
        return arr.Min();
    }
    public static void Main(string[] args)
    {
        int[] arr = { 5, 8, 2, 10, 3 };

        Console.WriteLine("Max: " + FindMax(arr));
        Console.WriteLine("Min: " + FindMin(arr));
    }
}

internal class B6
{
    public static int[] ReverseArray(int[] arr)
    {
        int[] copy = (int[])arr.Clone(); // tạo bản sao để không thay đổi mảng gốc
        Array.Reverse(copy);
        return copy;
    }

    public static void Main(string[] args)
    {
        int[] arr = { 1, 2, 3, 4, 5 };

        int[] reversed = ReverseArray(arr);

        Console.WriteLine("Mảng đảo ngược: " + string.Join(", ", reversed));
    }
}

internal class B7
{
    public static int[] FindDuplicates(int[] arr)
    {
        return arr.GroupBy(x => x)
                  .Where(g => g.Count() > 1)
                  .Select(g => g.Key)
                  .ToArray();
    }

    public static void Main(string[] args)
    {
        int[] arr = { 1, 2, 3, 2, 4, 5, 1 };

        int[] duplicates = FindDuplicates(arr);

        Console.WriteLine("Các giá trị trùng lặp: " + string.Join(", ", duplicates));
    }
}

internal class B8
{

    static bool xoa_phantu(int[] arr, ref int n, int x)
    {
        for (int i = 0; i < n; i++)
        {
            if (arr[i] == x)
            {
                for (int j = i; j < n - 1; j++)
                {
                    arr[j] = arr[j + 1];
                }
                n--; // giảm số phần tử
                return true;
            }
        }
        return false; // không tìm thấy
    }

    static void phatsinh_mang(int[] a, int n)
    {
        Random rnd = new Random();
        for (int i = 0; i < n; i++)
            a[i] = rnd.Next(1, 100); // số ngẫu nhiên từ 1 đến 99
    }

    public static void Main(string[] args)
    {
        Console.Write("Nhập số phần tử mảng: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        phatsinh_mang(arr, n);

        Console.WriteLine("Mảng ban đầu:");
        for (int i = 0; i < n; i++)
        {
            Console.Write(arr[i] + "  ");
        }
        Console.WriteLine();

        Console.Write("Nhập phần tử cần xóa: ");
        int x = int.Parse(Console.ReadLine());

        bool kq = xoa_phantu(arr, ref n, x);
        if (!kq)
        {
            Console.WriteLine("Không tìm thấy phần tử cần xóa.");
        }
        else
        {
            Console.WriteLine("Mảng sau khi xóa:");
            for (int i = 0; i < n; i++)
            {
                Console.Write(arr[i] + "  ");
            }
        }
    }
}

//9Requests 10 integers from the user and orders them by implementing the bubble sort algorithm.
//10Request a sentence from the user, then ask to enter a word. Search if the word appears in the phrase using the linear search algorithm.

internal class B9
{
    static void BubbleSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
            for (int j = 0; j < arr.Length - i - 1; j++)
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
    }

    public static void Main(string[] args)
    {
        int[] arr = new int[10];
        Console.WriteLine("Nhập 10 số nguyên:");
        for (int i = 0; i < 10; i++)
            arr[i] = int.Parse(Console.ReadLine());

        BubbleSort(arr);

        Console.WriteLine("Mảng sau khi sắp xếp:");
        foreach (int x in arr) Console.Write(x + " ");
    }
}


internal class B10
{
    static bool LinearSearch(string[] words, string target)
    {
        for (int i = 0; i < words.Length; i++)
            if (words[i].Equals(target, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    public static void Main(string[] args)
    {
        Console.Write("Nhập một câu: ");
        string sentence = Console.ReadLine();
        string[] words = sentence.Split(' ');

        Console.Write("Nhập từ cần tìm: ");
        string target = Console.ReadLine();

        if (LinearSearch(words, target))
            Console.WriteLine("Từ \"" + target + "\" có trong câu.");
        else
            Console.WriteLine("Không tìm thấy từ \"" + target + "\".");
    }


}
