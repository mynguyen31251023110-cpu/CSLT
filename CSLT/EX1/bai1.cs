using System.Diagnostics.CodeAnalysis;

Console.WriteLine("Hello: Nguyễn Ngọc Trà My");

//2.	Sum of Two Numbers 
int a = 6 + 11;
Console.WriteLine("6+11={0}",a);

// 3.	Divide Two Numbers 
int b = 30 / 2;
Console.WriteLine("30/2={0}", b);

// 4.  Specified Operations Results 
a = -1 + 4 * 6;
b = (35 + 5) % 7;
int c = 2 + 15 / 6 * 1 - 7 % 2;
Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine(c);

// 5.   Swap Two Numbers 
a = 5;
b = 6;
Console.WriteLine($"Truoc khi hoan doi a={a},b={b}");
int temp = a;
a = b;
b = temp;
Console.WriteLine($"Sau khi hoan doi a={a} , b={b}");

// 6.   Multiply Three Numbers 
a = 2; b = 3; c = 6;
int result= a * b * c;
Console.WriteLine("output:");
Console.WriteLine(a + "x" + b + "x" + c + "=" + result);

// 7.   Arithmetic Operations 
a = 25;  b = 4;
Console.WriteLine($"a+b={a-b}");
Console.WriteLine($"a-b={a-b}");
Console.WriteLine($"a*b={a*b}");
Console.WriteLine($"a mod b={a % b}");

// 8.   Multiplication Table 
Console.WriteLine("Output: ");
int num = Convert.ToInt32(Console.ReadLine());
for  (int i = 0; i <= 10; i++)
Console.WriteLine($"{num}*{i}={num*i}");




