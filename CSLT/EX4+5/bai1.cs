// 1 Write a program to read 10 numbers and find their average and sum
float n, sum = 0;
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Nhap so thu nhat" + i + ":");
    n = float.Parse(Console.ReadLine());
    sum += n;
}
Console.WriteLine("tong:" + sum);
Console.WriteLine("Trung binh:" + (sum / 10));

// 2Write a program to display the multiplication table of a given integer
Console.Write("Nhap so in bang cuu chuong");
int a = int.Parse(Console.ReadLine());
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{a}*{i}={a * i}");
}

// 3 Write a program to display a pattern like triangles with a number.
n = int.Parse(Console.ReadLine());
for (int i = 1; i <= n; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write(j);
    }
    Console.WriteLine();
}
// có khoảng cách 
n = int.Parse(Console.ReadLine());
int thor = 1;
for (int i = 1; i <= n; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write(thor + " ");
        thor++;
    }
    Console.WriteLine();
}
// tam giác 
n = int.Parse(Console.ReadLine());
thor = 1;
for (int e = 1; e <= n; e++)
{
    for (int space = (int)(n - e); space > 0; space--)
    {
        Console.Write("  ");
    }

    for (int j = 1; j <= e; j++)
    {
        Console.Write(thor + " ");
        thor++;
    }
    Console.WriteLine();
}
Console.ReadKey();

// 4 Write a program to display the n terms of harmonic series and their sum. 1 + 1 / 2 + 1 / 3 + 1 / 4 + 1 / 5... 1 / n term
int m;
double s = 0;
Console.Write("Nhap so n:");
m = int.Parse(Console.ReadLine());
Console.Write("Day dieu hoa:");
for ( int i = 1;i<=m;i++)
{
    s += 1.0 / i;
    Console.Write("1/" + i);
    if (i < m)
        Console.Write("+");
}
Console.WriteLine();
Console.WriteLine("Tong=" + s);

// 5 Write a program to find the ‘perfect’ numbers within a given number range ( tổng các ước )
int c = int.Parse(Console.ReadLine());
int d = int.Parse(Console.ReadLine());
for (int e=c;e<=d;e++)
{
    int se = 0;
    for ( int i =1 ; i<=e/2 ; i++)
        if (e%i==0) se += i;
    if (se == e && e != 0) Console.Write(e + " ");
}

// 6 Write a program to determine whether a given number is prime or not.
int k = int.Parse(Console.ReadLine());
bool prime = k >= 2;
for ( int i=2; i*i<=k&& prime;i++)
{
    if (k % i == 0) prime = false;
    Console.WriteLine(prime ? "Prime" : "Not Prime");
}

// 7 Write a program to check whether a triangle is Equilateral, Isosceles or Scalene.
double o = double.Parse(Console.ReadLine());
double b = double.Parse(Console.ReadLine());
double b2 = double.Parse(Console.ReadLine());
if (a+b>c && a+c>b && c+c>a)
{
    if (o == b && b == b2)
        Console.WriteLine("Equilateral");
    else if (o == b || b == b2 || o == b2)
        Console.WriteLine("Isoscel");
    else Console.WriteLine("Scalene");
}
else
{
    Console.WriteLine("Not a triangle");
}










