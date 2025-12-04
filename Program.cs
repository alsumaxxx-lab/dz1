using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World");
            Console.WriteLine();



            float a;
            float b;
            float c;
            Console.WriteLine("Введите два числа");
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            c = a + b;
            Console.WriteLine($"cумма={c}");
            if (a>b)
            {
                c = a - b;
            }
            else
            {
                c = b - a;
            }
            Console.WriteLine($"разность={c}");
            c = a * b;
            Console.WriteLine($"произведение={c}");
            if (a==0 || b==0)
            {
                Console.WriteLine("на ноль делить нельзя");
            }
            if (a > b)
            {
                c = a/b;
            }
            else
            {
                c = b/a;
            }
            Console.WriteLine($"частное={c}");
            Console.WriteLine();





            int age;
            Console.WriteLine("Введите возраст");
            age = int.Parse(Console.ReadLine());
            if (age < 12)
            {
                Console.WriteLine("Ребенок");


            }
            else if (age >= 18)
            {
                Console.WriteLine("Взрослый");
            }
            else
            {
                Console.WriteLine("Подросток");
            }
            Console.WriteLine();





            int t;
            Console.WriteLine("Введите любое число");
            t = int.Parse(Console.ReadLine());
            if (t % 2 == 0)
            {
                Console.WriteLine("четное");
            }
            else
            {
                Console.WriteLine("нечетное");
            }
            Console.WriteLine();






            int f;
            Console.WriteLine("Введите число");
            f = int.Parse(Console.ReadLine());
            if(f%15==0)
               {
                   Console.WriteLine("Делится на 3 и 5");
               }
            else
             {
               Console.WriteLine("не делится на 3 и 5");
             }
            Console.WriteLine();





            int n;
            int sum=0;
            Console.WriteLine("Введите число");
            n = int.Parse(Console.ReadLine());
            while (n!=0)
            {
                sum = sum + n;
                n--;
                
            }
            Console.WriteLine($"{sum}");
            Console.WriteLine();





            int m;
            Console.WriteLine("Введите число");
            m = int.Parse(Console.ReadLine());
            Console.WriteLine($"1*{m}={1*m}");
            Console.WriteLine($"2*{m}={2 * m}");
            Console.WriteLine($"3*{m}={3 * m}");
            Console.WriteLine($"4*{m}={4 * m}");
            Console.WriteLine($"5*{m}={5 * m}");
            Console.WriteLine($"6*{m}={6 * m}");
            Console.WriteLine($"7*{m}={7 * m}");
            Console.WriteLine($"8*{m}={8 * m}");
            Console.WriteLine($"9*{m}={9 * m}");
            Console.WriteLine($"10*{m}={10 * m}");
            Console.WriteLine();






            int r;
            int fac = 1;
            Console.WriteLine("Введите число");
            r = int.Parse(Console.ReadLine());
            while (r != 0)
            {
                fac = fac * r;
                r--;
            }
            Console.WriteLine($"{fac}");
            Console.WriteLine();




            
            string cod = "12345";
            string ccod = "";
            while (cod != ccod)
            {
                Console.WriteLine("Введите пароль");
                ccod = Console.ReadLine();

                if (ccod == cod)
                {
                    Console.WriteLine("Верный пароль");
                }
                else
                {
                    Console.WriteLine("Неверный пароль");
                }

            }
            Console.WriteLine();




            Console.WriteLine("Введите число");
            int ch;
            ch = int.Parse(Console.ReadLine());
            for (int l = 1; l <= ch; l++)
            {
                if (l % 2 == 0 || l % 3 == 0)
                {
                    Console.WriteLine(l);
                }

            }
            Console.ReadLine();






















































        }



     


    }
}
