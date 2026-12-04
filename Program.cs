Console.WriteLine("Самостоятельная работа№14");
//Задача 1
void SayHello() {
    Console.WriteLine("Привет! Добро пожаловать в программу.");
}
SayHello();

//Задача 2
void PrintSquare(int number)
{
    Console.WriteLine(number * number);
}
PrintSquare(7);

//Задача 3
int Sum(int a, int b)
{
    return a + b;
}
int result = Sum(15, 8);
Console.WriteLine(result);

//Задача 4.
bool IsEven(int number)
{
    return number % 2 == 0;
}
Console.Write("Введите число:  ");
int number1= int.Parse(Console.ReadLine());
if (IsEven(number1))
{
    Console.WriteLine("Число чётное");
}
else
{
    Console.WriteLine("Число нечетное");
}

//Задача 5.
double CalculatePrice(double price, int count)
{
    return price * count;
}
Console.Write("Введите цену: ");
double price = double.Parse(Console.ReadLine());
Console.Write("Введите количество: ");
int count = int.Parse(Console.ReadLine());
double total = CalculatePrice(price, count);
Console.WriteLine("Итоговая стоимость:  " + total);

//Задача 6
bool IsInRange(int number, int min, int max)
{
    return number >= min && number <= max;
}
Console.Write("Введите число: ");
int num = int.Parse(Console.ReadLine());
if (IsInRange(num, 10, 50))
{
    Console.WriteLine("Число входит в диапазон");
}
else
{
    Console.WriteLine("Число не входит в диапазон");
}
