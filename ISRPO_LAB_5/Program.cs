using System.ComponentModel.Design;
using System.Runtime.CompilerServices;

namespace ISRPO_LAB_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //try
            //{
            //    int x = Convert.ToInt32(Console.ReadLine());
            //    int y = x / 0;
            //    Console.WriteLine($"Результат: {y}");
            //}
            //catch (DivideByZeroException ex) {
            //    Console.WriteLine($"Ошибка {ex.Message}");
            //}
            //catch (FormatException ex) {
            //    Console.WriteLine($"Ошибка { ex.Message}");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Ошибка {ex.Message}");
            //}
            //finally { 
            //    Console.WriteLine($"Блок finally");
            //}
            //Console.WriteLine($"Конец программы");

            //while (true)
            //{
            //    Console.Write("Введите первое число: ");
            //    double num1 = Convert.ToDouble(Console.ReadLine());
            //    Console.Write("Введите второе число: ");
            //    double num2 = Convert.ToDouble(Console.ReadLine());

            //    Console.Write("Введите операцию (+, -, *, /):");
            //    string? op = Console.ReadLine();

            //    double result = 0;
            //    try
            //    {
            //        switch (op)
            //        {
            //            case "+": result = num1 + num2; break;
            //            case "-": result = num1 - num2; break;
            //            case "*": result = num1 * num2; break;
            //            case "/":
            //                if (num2 == 0)
            //                    throw new DivideByZeroException("Нельзя делить на ноль!");
            //                result = num1 / num2; break;
            //            default: Console.WriteLine("Неизветсная операция!"); return;
            //        }
            //    }
            //    catch (FormatException)
            //    {
            //        Console.WriteLine("Ошибка ввода! Введите корректные числа. ");
            //    }
            //    catch (DivideByZeroException ex)
            //    {
            //        Console.WriteLine($"Ошибка: {ex.Message}");
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
            //    }
            //    finally
            //    {
            //        Console.WriteLine(result);
            //        Console.WriteLine("Работа калькулятора завершена.");
            //    }
            //}


            //int num = 12;
            //Console.WriteLine(num.ToString());
            //bool b = true;
            //Console.WriteLine(b.ToString());
            //DateTime now = DateTime.Now;
            //Console.WriteLine(now.ToString());
            //object me = new();
            //Console.WriteLine(me.ToString());

            //int age = int.Parse("27");
            //DateTime birt = DateTime.Parse("4 July 1980");
            //Console.WriteLine($"I was born {age} years ago. ");
            //Console.WriteLine($"my birthday is {birt}. ");
            //Console.WriteLine($"my birthday is {birt:D}. ");

            //Console.Write("Введите сумму: ");
            //string? am = Console.ReadLine();
            //try
            //{
            //    decimal amValue = decimal.Parse(am);
            //} catch (FormatException) when (am.Contains("$"))
            //{
            //    Console.WriteLine("В уммах нельзя использовать знак доллара!");
            //} catch (FormatException)
            //{
            //    Console.WriteLine("Суммы должны содержать только цифры!");
            //}

            //int x = int.MaxValue - 1;
            //Console.WriteLine($"Initial value: {x}");
            //x++;
            //Console.WriteLine($"After incrementing: {x}");
            //x++;
            //Console.WriteLine($"After incrementing: {x}");
            //x++;
            //Console.WriteLine($"After incrementing: {x}");

            //try
            //{
            //    checked
            //    {
            //        int x = int.MaxValue - 1;
            //        Console.WriteLine($"Initial value: {x}");
            //        x++;
            //        Console.WriteLine($"After incrementing: {x}");
            //        x++;
            //        Console.WriteLine($"After incrementing: {x}");
            //        x++;
            //        Console.WriteLine($"After incrementing: {x}");

            //    }


            //}
            //catch (OverflowException)
            //{
            //    Console.WriteLine("the code overflowed but i caught the exception");
            //}

            //static double Add(double a, double b)
            //{
            //    return a + b;
            //}
            //double a = 4.5;
            //double b = 2.5;
            //double ans = Add(a,b);
            //Console.WriteLine($"{a} + {b} = {ans}");
            //Console.WriteLine("Нажмите Enter");
            //Console.ReadLine();

            //static double Add(double a, double b) { return a + b; }
            //static double Subtract(double a, double b) { return a - b; }
            //static double Multiplication(double a, double b) { return a * b; }
            //static double Division(double a, double b) { return a / b; }
            //static double Pow(double a, double b) { return Math.Pow(a, b); }

            //while (true)
            //{
            //    string? reset = Console.ReadLine();
            //    if (reset == "exit")
            //    {
            //        break;
            //    }
            //    Console.Write("Введите первое число: ");
            //    double num1 = Convert.ToDouble(Console.ReadLine());
            //    Console.Write("Введите второе число: ");
            //    double num2 = Convert.ToDouble(Console.ReadLine());

            //    Console.Write("Введите операцию (+, -, *, /, ^):");
            //    string? op = Console.ReadLine();

            //    double result = 0;
            //    try
            //    {
            //        switch (op)
            //        {
            //            case "+": result = Add(num1,num2); break;
            //            case "-": result = Subtract(num1, num2); break;
            //            case "*": result = Multiplication(num1, num2); break;
            //            case "^": result = Pow(num1, num2); break;
            //            case "/":
            //                if (num2 == 0)
            //                    throw new DivideByZeroException("Нельзя делить на ноль!");
            //                result = Division(num1, num2); break;
            //            default: Console.WriteLine("Неизветсная операция!"); return;

            //        }
            //    }
            //    catch (FormatException)
            //    {
            //        Console.WriteLine("Ошибка ввода! Введите корректные числа. ");
            //    }
            //    catch (DivideByZeroException ex)
            //    {
            //        Console.WriteLine($"Ошибка: {ex.Message}");
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
            //    }
            //    finally
            //    {
            //        Console.WriteLine(result);
            //        Console.WriteLine("Работа калькулятора завершена.");
            //        Console.Write("Продолжить? ");
            //}
            //static double Division(double a, double b) { return a / b; }

            //Console.Write("Введите делимое: ");
            //double num1 = Convert.ToDouble(Console.ReadLine());
            //double num2 = 0.0;
            //while (true)
            //{
            //    Console.Write("Введите делитель: ");
            //     num2 = Convert.ToDouble(Console.ReadLine());
            //    if (num2 == 0)
            //    {
            //        Console.WriteLine("Делить на ноль нельзя! ");
            //        continue;
            //    }
            //    else { break; }

            //}
            //Console.WriteLine(Division(num1,num2));

            //FormatException
            //while (true) 
            //{
            //    try
            //    {
            //        int num = Convert.ToInt32(Console.ReadLine());
            //        if (num > 0)
            //        {
            //            break;
            //        }
            //    }
            //    catch (FormatException)
            //    {
            //        Console.WriteLine("Вводите только целые числа!");
            //    }
            //}

            //while (true)
            //{
            //    Console.Write("Введите первое число: ");
            //    double num1 = Convert.ToDouble(Console.ReadLine()); // Обьявнела некорретная переменная, нужно переименновать
            //    Console.Write("Введите второе число: ");
            //    double num2 = Convert.ToDouble(Console.ReadLine()); // Неверный формать данных, нужно добавить конвертацию даннных

            //    Console.Write("Введите операцию (+, -, *, /):");
            //    string? op = Console.ReadLine();

            //    double result = 0;
            //    try
            //    {
            //        switch (op)
            //        {
            //            case "+": result = num1 + num2; break;
            //            case "-": result = num1 - num2; break;
            //            case "*": result = num1 * num2; break;
            //            case "/": if (num2 == 0) {throw new DivideByZeroException("нельзя делить на ноль!");} 
            //                break; // Отсутвует проверка деления, нужно добавить
            //            default: Console.WriteLine("Неизветсная операция!"); return;
            //        }
            //    }
            //    catch (FormatException)
            //    {
            //        Console.WriteLine("Ошибка ввода! Введите корректные числа. ");
            //    }
            //    catch (DivideByZeroException ex)
            //    {
            //        Console.WriteLine($"Ошибка: {ex.Message}");
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
            //    }
            //    finally
            //    {
            //        Console.WriteLine(result);
            //        Console.WriteLine("Работа калькулятора завершена.");
                }
            }
        }
    }
}

