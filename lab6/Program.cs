

//try {

//    int x = int.Parse(Console.ReadLine());
//    int y = int.Parse(Console.ReadLine());
//    int res = x / y;
//    Console.WriteLine($"Res: {res}");
//} catch (DivideByZeroException ex) {
//    Console.WriteLine($"Error: {ex.Message}");
//} catch (FormatException ex) {
//    Console.WriteLine($"error {ex.Message}");
//}catch(Exception ex) {
//    Console.WriteLine($"Error: {ex.Message}");
//}
//finally {
//    Console.WriteLine("Processing");
//} 
//Console.WriteLine("End program");
//try {
//    Console.Write("Enter number 1" ;
//    Double num1 = double.Parse(Console.ReadLine());
//    Console.Write("Enter number 2 ");
//    Double num2 = double.Parse(Console.ReadLine());
//    Console.Write("enter the operaton (=,-,*,/)");
//    string? operation = Console.ReadLine();
//    Double res = 0;
//    switch (operation) {
//        case "+": res = num1 + num2; break;
//        case "-": res = num1 - num2; break;
//        case "*": res = num1 * num2; break;
//        case "/":
//            if (num2 == 0) {
//                throw new DivideByZeroException("Делаить на ноль нельзя");
//            }
//            res = num1 / num2; break;
//        default: Console.WriteLine("Unknown operation"); break;
//    }
//} catch (FormatException ex) {
//    Console.WriteLine($"Error: {ex.Message}");
//} catch (DivideByZeroException ex) {
//    Console.WriteLine($"Error: {ex.Message}");
//} catch (Exception ex) {
//    Console.WriteLine($"Error: {ex.Message}");
//} finally {
//    Console.WriteLine("Work is done");

////}
//using System.Data;

//int num = 12;
//Console.WriteLine(num.ToString());
//Console.WriteLine(num.GetType());
//bool test = true;
//Console.WriteLine(test.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.GetType());
//int age = int.Parse("gfdf");
//Console.WriteLine(age);
//DateTime bd = DateTime.Parse("31 May 2009");
//Console.WriteLine(bd);
//Console.WriteLine($"{bd:D}");
//string input = Console.ReadLine();
//if (int.TryParse(input, out int res)) {
//    Console.WriteLine(res);
//} else {
//    Console.WriteLine("error");
//}
//checked { 
//    byte num = byte.MaxValue - 1;
//    Console.WriteLine(num);
//    num++;
//    Console.WriteLine(num);
//    num++;
//    Console.WriteLine(num);
//}

//double Add(double a, double b) {
//    return a * b;
//}
//double a = 4.5;
//double b = 2.5;
//Console.WriteLine(Add(a,b));
//Console.Write("Введите сумму: ");
//string? amount = Console.ReadLine();
//try {
//    decimal amountValue = decimal.Parse(amount);
//}catch(FormatException) when (amount.Contains("$")) {
//    Console.WriteLine("no $");
//}catch (FormatException) {
//    Console.WriteLine("only numbers");
//}

//САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ
//ЗАДАНИЕ 1
using System;

string exit = "";
while (exit == "")
{
    try
    {
        Console.Write("Enter number 1: ");
        Double num1 = double.Parse(Console.ReadLine());
        Console.Write("Enter number 2: ");
        Double num2 = double.Parse(Console.ReadLine());
        Console.Write("enter the operaton (=,-,*,/, ^)");
        string? operation = Console.ReadLine();
        switch (operation)
        {
            case "+": Console.WriteLine(Add(num1, num2)); break;
            case "^": Console.WriteLine(Stepen(num1, num2)); break;
            case "-": Console.WriteLine(Subtract(num1, num2)); break;
            case "*": Console.WriteLine(Myltiply(num1, num2)); break;
            case "/":
                if (num2 == 0)
                {
                    throw new DivideByZeroException("Делить на ноль нельзя");
                }
                Console.WriteLine(Division(num1, num2)); break;
            default: Console.WriteLine("Unknown operation"); break;
        }
        Console.WriteLine("Продолжить?(Press Enter/Exit)");
        exit = Console.ReadLine();

    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Work is done");
    }
}
static double Add(double a, double b) { return a + b; }
static double Subtract(double a, double b) { return a - b; }
static double Division(double a, double b) { return a / b; }
static double Myltiply(double a, double b) { return a * b; }
static double Stepen(double a, double b) { return Math.Pow(a, b); }