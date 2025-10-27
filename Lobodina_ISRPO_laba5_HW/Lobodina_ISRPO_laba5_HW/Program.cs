//ТЕСТ 
//1. Ничего
// 2. void ShowWelcomeMessage()
// 3. Метод вызовет ошибку компиляции
// 4. void PrintNumber(int number)
// 5. PrintMessage("Hello, World!")
//2
//void GreetUser(string name)
//{
//    Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
//}
//GreetUser("Алексей");
//3
//int AddNumbers(int a, int b)
//{
//    return a + b;
//}
//int result = AddNumbers(5, 3);
//Console.WriteLine($"Сумма: {result}");
//4
//bool IsEven(int number)
//{
//    return number % 2 == 0;
//}
//Console.WriteLine($"10 четное: {IsEven(10)}");
//Console.WriteLine($"7 четное: {IsEven(7)}");
//5
//int FindMax(int[] numbers)
//{
//    int max = numbers[0];
//    for (int i = 1; i < numbers.Length; i++)
//    {
//        if (numbers[i] > max)
//        {
//            max = numbers[i];
//        }
//    }
//    return max;
//}
//int[] numbers = [3, 7, 2, 9, 1];
//Console.WriteLine($"Максимальное число: {FindMax(numbers)}");
//6
//double ConvertCelsiusToFahrenheit(double celsius)
//{
//    return celsius * 9 / 5 + 32;
//}
//double celsius = 25;
//double fahrenheit = ConvertCelsiusToFahrenheit(celsius);
//Console.WriteLine($"{celsius}°C = {fahrenheit}°F");
//7
//int CountVowels(string text)
//{
//    int count = 0;
//    string vowels = "aeiouаеёиоуыэюя";
//    foreach (char c in text.ToLower())
//    {
//        if (vowels.Contains(c))
//        {
//            count++;
//        }
//    }
//    return count;
//}
//string text = "Hello World";
//Console.WriteLine($"Количество гласных: {CountVowels(text)}");
//8
//string GeneratePassword(int length)
//{
//    Random random = new Random();
//    string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
//    char[] password = new char[length];
//    for (int i = 0; i < length; i++)
//    {
//        password[i] = chars[random.Next(chars.Length)];
//    }
//    return new string(password);
//}
//string password = GeneratePassword(8);
//Console.WriteLine($"Сгенерированный пароль: {password}");
//9
//bool IsPalindrome(string text)
//{
//    string cleanText = text.ToLower().Replace(" ", "");
//    for (int i = 0; i < cleanText.Length / 2; i++)
//    {
//        if (cleanText[i] != cleanText[cleanText.Length - 1 - i])
//        {
//            return false;
//        }
//    }
//    return true;
//}
//Console.WriteLine($"'топот' палиндром: {IsPalindrome("топот")}");
//Console.WriteLine($"'hello' палиндром: {IsPalindrome("hello")}");
//10
//int[] ReverseArray(int[] array)
//{
//    int[] reversed = new int[array.Length];
//    for (int i = 0; i < array.Length; i++)
//    {
//        reversed[i] = array[array.Length - 1 - i];
//    }
//    return reversed;
//}
//int[] original = [1, 2, 3, 4, 5];
//int[] reversed = ReverseArray(original);
//Console.WriteLine($"Исходный: [{string.Join(", ", original)}]");
//Console.WriteLine($"Развернутый: [{string.Join(", ", reversed)}]");
//11
//double Add(double a, double b) => a + b;
//double Subtract(double a, double b) => a - b;
//double Multiply(double a, double b) => a * b;
//double Divide(double a, double b) => b != 0 ? a / b : double.NaN;
//void Calculator()
//{
//    while (true)
//    {
//        Console.WriteLine("\n=== КАЛЬКУЛЯТОР ===");
//        Console.WriteLine("1. Сложение");
//        Console.WriteLine("2. Вычитание");
//        Console.WriteLine("3. Умножение");
//        Console.WriteLine("4. Деление");
//        Console.WriteLine("0. Выход");
//        Console.Write("Выберите операцию: ");
//        string choice = Console.ReadLine();
//        if (choice == "0") break;
//        if (choice != "1" && choice != "2" && choice != "3" && choice != "4")
//        {
//            Console.WriteLine("Неверный выбор!");
//            continue;
//        }
//        Console.Write("Введите первое число: ");
//        double num1 = Convert.ToDouble(Console.ReadLine());
//        Console.Write("Введите второе число: ");
//        double num2 = Convert.ToDouble(Console.ReadLine());
//        double result = 0;
//        string operation = "";
//        switch (choice)
//        {
//            case "1":
//                result = Add(num1, num2);
//                operation = "+";
//                break;
//            case "2":
//                result = Subtract(num1, num2);
//                operation = "-";
//                break;
//            case "3":
//                result = Multiply(num1, num2);
//                operation = "*";
//                break;
//            case "4":
//                result = Divide(num1, num2);
//                operation = "/";
//                if (double.IsNaN(result))
//                {
//                    Console.WriteLine("Ошибка: деление на ноль!");
//                    continue;
//                }
//                break;
//        }
//        Console.WriteLine($"{num1} {operation} {num2} = {result}");
//    }
//}
//Calculator();
//12
//bool IsPrime(int number)
//{
//    if (number < 2) return false;
//    if (number == 2) return true;
//    if (number % 2 == 0) return false;

//    for (int i = 3; i * i <= number; i += 2)
//    {
//        if (number % i == 0)
//        {
//            return false;
//        }
//    }
//    return true;
//}
//void PrintPrimesUpTo(int n)
//{
//    Console.WriteLine($"Простые числа до {n}:");
//    for (int i = 2; i <= n; i++)
//    {
//        if (IsPrime(i))
//        {
//            Console.Write($"{i} ");
//        }
//    }
//    Console.WriteLine();
//}
//Console.WriteLine($"17 простое: {IsPrime(17)}");
//Console.WriteLine($"15 простое: {IsPrime(15)}");
//PrintPrimesUpTo(30);