using System.Diagnostics.Tracing;

namespace Lab_5___Lepilkin_Maksim___ISP_232
{
    internal class Program
    {
        static void Main()
        {
            //void SayHello()
            //{
            //    string a = Console.ReadLine();
            //    Console.WriteLine(a);
            //}
            //SayHello();
            //Console.WriteLine("What's your name?");
            //string arg = Console.ReadLine();
            //Console.WriteLine("What's your language?");
            //string lan = Console.ReadLine();
            //void Nation()
            //{
            //    if (lan == "rus")
            //    {
            //        Console.WriteLine($"Здарова, {arg}");
            //    }
            //    else if (lan == "eng")
            //    {
            //        Console.WriteLine($"hello, {arg}");

            //    }
            //    else if (lan == "dech")
            //    {
            //        Console.WriteLine($"Guten tag, {arg}");
            //    }
            //    else
            //    {
            //        Console.WriteLine("wrong language");
            //    }

            //void print(string message)
            //{
            //    Console.WriteLine(message);
            //}
            //print("hello");

            //void Sum(int n, int m)
            //{
            //    int res = n + m;
            //    Console.WriteLine($"Результат: {res}");
            //}
            //Sum(1, 2);

            //void age()
            //{
            //    string name = Console.ReadLine();
            //    int age1 = int.Parse(Console.ReadLine());
            //    string unv = Console.ReadLine();
            //    Console.Write($"Name: {name}, ");
            //    Console.Write($"Age: {age1}, ");
            //    Console.Write($"Unv: {unv}");
            //}
            //age();

            //string Message()
            //{
            //    return "Hello";
            //}
            //int Num()
            //{
            //    return 1;
            //}
            //Console.WriteLine(Message());
            //string mes = Message();
            //Console.WriteLine(mes);

            //Random n = new Random();
            //int m = n.Next(1,100);
            //Console.WriteLine(m);
            //void SayHello() => Console.WriteLine("Здравствуйте");
            //void SayGoodbye() => Console.WriteLine("До свидания");
            //string GetWeather()
            //{
            //    string[] Weathers = ["солнечно", "пасмурно", "ну темно"];
            //    Random random = new Random();
            //    int index = random.Next(0, Weathers.Length);
            //    return Weathers[index];
            //}
            //SayHello();
            //Console.WriteLine($"сегодня погода: {GetWeather()}");
            //SayGoodbye();

            //int Factorial(int n)
            //{
            //    if (n == 1) return 1;
            //    return n * Factorial(n - 1);
            //}
            //int factorial = Factorial(4);
            //int factorial2 = Factorial(5);
            //int factorial3 = Factorial(6);
            //Console.WriteLine(factorial);
            //Console.WriteLine(factorial2);
            //Console.WriteLine(factorial3);

            //void Compare(int[] numbers1, int[] numbers2)
            //{
            //    int numbers1Sum = Sum(numbers1);
            //    int numbers2Sum = Sum(numbers2);

            //    if (numbers1Sum > numbers2Sum)
            //        Console.WriteLine("сумма чисел из массива numbers1 больше");
            //    else if (numbers1Sum < numbers2Sum)
            //        Console.WriteLine("сумма чисел из массива numbers2 больше");
            //    else
            //        Console.WriteLine("суммы чисел обоих массивов равны");

            //    int Sum(int[] numbers)
            //    {
            //        int result = 0;
            //        foreach (int number in numbers)
            //            result += number;
            //        return result;
            //    }
            //}

            //int Sum(int[] numbers)
            //{
            //    int limit = 0;
            //    int result = 0;

            //    foreach (int number in numbers)
            //    {
            //        if (IsPassed(number))
            //            result += number;
            //    }
            //    return result;

            //    bool IsPassed(int number)
            //    {
            //        return number > limit;
            //    }
            //}

            // задание 1

            // 1.Ничего
            // 2.void ShowWelcomeMessage()
            // 3.Метод вызовет ошибку компиляции
            // 4.void PrintNumber(int number)
            // 5.PrintMessage("Hello, World!")

            // задание 2

            //void GreetUser()
            //{
            //    Console.Write("Write your name: ");
            //    string name = Console.ReadLine();
            //    Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
            //}
            //GreetUser();

            // задание 3

            //void AddNumbers(int a , int b)
            //{
            //    Console.WriteLine(a + b);
            //}

            //int a = int.Parse(Console.ReadLine());
            //int b = int.Parse(Console.ReadLine());
            //AddNumbers(a,b);

            // задание 4

            //void IsEven(int num)
            //{
            //    bool z = false;
            //    if (num % 2 == 0)
            //    {
            //        z = true;
            //        Console.WriteLine(z);
            //    }
            //    else
            //    {
            //        z = false;
            //        Console.WriteLine(z);
            //    }
            //}

            //int num = int.Parse(Console.ReadLine());
            //IsEven(num);

            // задание 5

            //void FindMax()
            //{
            //    int[] mas = [3, 4, 7 , 99, 156, 50, 5];
            //    int max = mas[0];
            //    for (int i = 0; i < mas.Length - 1; i++)
            //    {
            //        if (mas[i] > max)
            //        {
            //            max = mas[i];
            //        }
            //    }
            //    Console.WriteLine(max);
            //}
            //FindMax();

            // задание 6

            //void ConvertCelsiusToFahrenheit(int C)
            //{
            //    int F = C * 9 / 5 + 32;
            //    Console.WriteLine($"Фаренгейт: {F}");
            //}
            //Console.Write("Введите градусы: ");
            //int C = int.Parse(Console.ReadLine());
            //ConvertCelsiusToFahrenheit(C);

            // задание 7

            //void CountVowels(string word)
            //{
            //    int c = 0;
            //    for(int i = 0; i < word.Length; i++)
            //    {
            //        if (word[i] == 'a' || word[i] == 'e' || word[i] == 'i' || word[i] == 'o' || word[i] == 'u') 

            //        {
            //            c++;
            //        }
            //    }
            //    Console.WriteLine(c);

            //}
            //string word = Console.ReadLine();
            //CountVowels(word);

            // задание 8

            //void GeneratePassword(int length)
            //{
            //    string password = "";

            //    for (int i = 1; i <= length; i++)
            //    {
            //        if (i <= 3)
            //        {
            //            password += (char)('a' + i - 1);
            //        }
            //        else if (i <= 6)
            //        {
            //            password += (i - 4).ToString();
            //        }
            //        else
            //        {
            //            password += (char)('A' + i - 7);
            //        }

            //    }
            //    Console.WriteLine(password);

            //}
            //int lengh = int.Parse(Console.ReadLine());
            //GeneratePassword(lengh);

            // задание 8 (Версия 2)
            //void GeneratePassword(int length)
            //{
            //    string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            //    string digits = "0123456789";
            //    string allChars = letters + letters.ToLower() + digits;

            //    Random random = new Random();

            //    string password = "";
            //    for (int i = 0; i < length; i++)
            //    {
            //        int randomIndex = random.Next(allChars.Length);
            //        password += allChars[randomIndex];
            //    }
            //    Console.WriteLine(password);
            //}
            //int length = int.Parse(Console.ReadLine());
            //GeneratePassword(length);

            // задание 9

            //void IsPalindrome(string str)
            //{
            //    string res = "";
            //        for (int i = str.Length - 1; i >= 0; i--)
            //    {
            //        res += str[i];
            //    }
            //    if (res == str)
            //    {
            //        Console.WriteLine("палиндром");
            //    }
            //    else
            //    {
            //        Console.WriteLine("не палиндром");
            //    }
            //}
            //string str = Console.ReadLine();
            //IsPalindrome(str);

            // задание 10

            //void ReverseArray(int tr)
            //{
            //    List<string> ms = new List<string>();
            //    for (int i = 0; i < tr; i++)
            //    {
            //        string o = Console.ReadLine();
            //        ms.Add(o);
            //    }
            //    for (int i = ms.Count - 1; i >= 0; i--)
            //    {
            //        Console.Write(ms[i] + " ");
            //    }
            //}
            //int tr = int.Parse(Console.ReadLine());
            //ReverseArray(tr);

            // задание 11
            //string inp = Console.ReadLine();
            //int a = int.Parse(Console.ReadLine());
            //int b = int.Parse(Console.ReadLine());

            //if (inp == "+")
            //{
            //    void sum(int a, int b)
            //    {
            //        int res = a + b;
            //       Console.WriteLine(res);
            //    }
            //    sum(a, b);
            //}
            //else if (inp == "-")
            //{
            //    void sum(int a, int b)
            //    {
            //        int res = a - b;
            //        Console.WriteLine(res);
            //    }
            //    sum(a, b);
            //}
            //else if (inp == "*")
            //{
            //    void sum(int a, int b)
            //    {
            //        int res = a * b;
            //        Console.WriteLine(res);
            //    }
            //    sum(a, b);
            //}
            //else if (inp == "/")
            //{
            //    void sum(int a, int b)
            //    {
            //        int res = a / b;
            //        Console.WriteLine(res);
            //    }
            //    sum(a, b);
            //}

            // задание 12
            void IsPrime(int number)
            {
                if (number < 2)
                {
                    Console.WriteLine($"{number} - не простое число");
                    return;
                }

                if (number == 2)
                {
                    Console.WriteLine($"{number} - простое число");
                    return;
                }

                if (number % 2 == 0)
                {
                    Console.WriteLine($"{number} - не простое число");
                    return;
                }

                for (int i = 3; i * i <= number; i += 2)
                {
                    if (number % i == 0)
                    {
                        Console.WriteLine($"{number} - не простое число");
                        return;
                    }
                }

                Console.WriteLine($"{number} - простое число");
            }

            static void PrintPrimesUpTo(int n)
            {
                Console.WriteLine($"Простые числа до {n}:");

                if (n >= 2)
                {
                    Console.Write("2 ");
                }

                for (int i = 3; i <= n; i += 2)
                {
                    int divisor = 0;

                    for (int j = 3; j * j <= i; j += 2)
                    {
                        if (i % j == 0)
                        {
                            divisor = j;
                            break;
                        }
                    }

                    if (divisor == 0)
                    {
                        Console.Write(i + " ");
                    }
                }
                Console.WriteLine();
            }
            int num = int.Parse(Console.ReadLine());
            IsPrime(num);
            PrintPrimesUpTo(num);

        }
    }
    
}
