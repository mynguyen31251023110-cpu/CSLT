// 12. Repeat Number in Rows 
using System.ComponentModel.Design;

int a = 25;
Console.WriteLine($"{a}{a}{a}{a}");
Console.WriteLine($"{a} {a} {a} {a}");
Console.WriteLine($"{a}{a}{a}{a} {a} {a} {a} {a}");

// 14. Celsius to Kelvin and Fahrenheit 
float celsius = 30.0f;
float fahrenheit = (celsius * 1.8f) + 32;
float kelvin = celsius + 273;
Console.WriteLine($"{fahrenheit}");
Console.WriteLine($"{kelvin}");

// 15. Remove Character by Index 
string input = "w3resource";
Console.WriteLine(input.Remove(1, 1));
Console.WriteLine(input.Remove(9, 1));
Console.WriteLine(input.Remove(0, 1));

// 17. Add First Character to Front and Back 
string tr = "The quick brown fox jumps over the lazy dog";
if (tr.Length >= 1)
{
    char first = tr[0];
    Console.WriteLine(first + tr + first);
}

// 19. Sum or Triple Sum of Integers 
int x = 5, y = 5;
int sum = x + y;
if (x == y)
{
    Console.WriteLine(sum * 3);
}
else
{
    Console.WriteLine(sum);
}

// 20. Absolute Difference or Double It 
int n1 = 20, n2 = 10;
int diff = Math.Abs(n1 - n2);
if (n1 > n2)
{
    Console.WriteLine(diff * 2);
}
else
{
    Console.WriteLine(diff);
}

// 21. Check for 20 or Sum Equals 20 
int c = 11;
int b = 9;
bool CheckFor20(int c, int b)
{
    return c == 20 || b == 20 || (c + b == 20);
}
Console.WriteLine(CheckFor20(c, b));

// 25. Print Odd Numbers 1 to 99 
for (int i = 1; i < 50; i += 2)
{
    Console.WriteLine(i);
}

// 27. Sum of Digits in Integer 
int n = Convert.ToInt32(Console.ReadLine());
int tongchuso = 0;
while (n != 0)
{
    tongchuso += n % 10;
    n /= 10;
}
Console.WriteLine("Sum of the digits of the said integer:" + tongchuso);

// 28. Reverse Words in Sentence 
string line = "Display the pattern like pyramid using the alphabet";
Console.WriteLine("Original String: Display the pattern like pyramid using the alphabet. ");
string result = string.Join(" ", line.Split(' ').Reverse());
Console.WriteLine("Reverse string:" + result);

//30. Hexadecimal to Decimal 
string hexValue = "4B0";
try
{
    int decimaValue = Convert.ToInt32(hexValue, 16);
    Console.WriteLine("Hexadecimal number:" + hexValue);
    Console.WriteLine("Convert to-");
    Console.WriteLine("Decimal number:" + decimaValue);
}
catch
{
    Console.WriteLine("Định dạng số tp không hợp lệ ");
}

// 33. Check Multiple of 3 or 7 
if (int.TryParse(Console.ReadLine(), out int na) && na>0)
{
    bool ketqua  = (na % 3 == 0 || na % 7 == 0);
    Console.WriteLine(ketqua);
}
else
{
    Console.WriteLine("Please enter a valid positive integer.");
}
        


