//1. Write a C# Sharp program that takes two numbers as input and performs an operation (+,-,*,x,/) on them and displays the result.
Console.WriteLine("=== Bai 1: Calculator ===");
Console.Write("Nhap so thu nhat: ");
double a1 = double.Parse(Console.ReadLine());
Console.Write("Nhap phep toan (+, -, *, x, /): ");
char op = char.Parse(Console.ReadLine());
Console.Write("Nhap so thu hai: ");
double b1 = double.Parse(Console.ReadLine());
double result = 0;
if (op == '+') result = a1 + b1;
else if (op == '-') result = a1 - b1;
else if (op == '*' || op == 'x') result = a1 * b1;
else if (op == '/')
{
    if (b1 != 0) result = a1 / b1;
    else Console.WriteLine("Khong the chia cho 0");
}
else Console.WriteLine("Phep toan khong hop le");
Console.WriteLine("Ket qua: " + result);
Console.WriteLine();

//2. Write a C# Sharp program to display certain values of the function x = y2 + 2y + 1 (y from -5 to 5).
Console.WriteLine("=== Bai 2: x = y^2 + 2y + 1 ===");
for (int y = -5; y <= 5; y++)
{
    int x = y * y + 2 * y + 1;
    Console.WriteLine($"y = {y}, x = {x}");
}
Console.WriteLine();

//3. Write a C# Sharp program that takes distance and time and displays speed.
Console.WriteLine("=== Bai 3: Tinh toc do ===");
Console.Write("Nhap quang duong (km): ");
double distance = double.Parse(Console.ReadLine());
Console.Write("Nhap gio: ");
int hours = int.Parse(Console.ReadLine());
Console.Write("Nhap phut: ");
int minutes = int.Parse(Console.ReadLine());
Console.Write("Nhap giay: ");
int seconds = int.Parse(Console.ReadLine());
double totalHours = hours + minutes / 60.0 + seconds / 3600.0;
double speedKmH = distance / totalHours;
double speedMilesH = speedKmH * 0.621371;
Console.WriteLine("Toc do (km/h): " + speedKmH);
Console.WriteLine("Toc do (miles/h): " + speedMilesH);
Console.WriteLine();

//4. Write a C# Sharp program to calculate surface and volume of a sphere.
Console.WriteLine("=== Bai 4: Hinh cau ===");
Console.Write("Nhap ban kinh: ");
double r = double.Parse(Console.ReadLine());
double surface = 4 * Math.PI * r * r;
double volume = 4.0 / 3.0 * Math.PI * r * r * r;
Console.WriteLine("Dien tich: " + surface);
Console.WriteLine("The tich: " + volume);
Console.WriteLine();

//5. Write a C# Sharp program that takes a character and checks it.
Console.WriteLine("=== Bai 5: Kiem tra ky tu ===");
Console.Write("Nhap 1 ky tu: ");
char c = char.Parse(Console.ReadLine());
if ("aeiouAEIOU".Contains(c))
{
    Console.WriteLine("La nguyen am (vowel)");
}
else if (char.IsDigit(c))
{
    Console.WriteLine("La chu so (digit)");
}
else
{
    Console.WriteLine("La ky tu khac");
}