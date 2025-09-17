using System;
using System.Runtime.Serialization.Formatters;
namespace Hello
{
    public class Example1
    {
       public static void Main()
        {
            int m = 2;
            while (m <= 100)
            {
                Console.WriteLine( "Even Number: "+ m);
                m += 2; 
            }

            int k = 2;
            do
            {
                Console.WriteLine("Even number: " + k);
                k += 2;
            } 
            while (k <= 100);

            int l = 1;
            while (l <= 100)
            {
                Console.WriteLine("Odd Number: " + l);
                l += 2;
            }

            int o = 1;
            do
            {
                Console.WriteLine("Odd number: " + o);
                o += 2;
            }
            while (o <= 100);


            for (int n = 0; n < 100; n++)
                if (n % 2 != 0)
                {
                    Console.WriteLine("odd number:" + n);
                }
            for (int i =0; i< 100;i++)
                if(i%2==0)
                {
                    Console.WriteLine("even number:" + i);
                }
             string name = "Prasanth";
            for(int i =1; i<11;i++)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine("Hello World");

            int a = 30, b = 20;
            int c = a+ b;
            int d = a - b;
            int e = a * b;
            int f = a / b;
            if(a>b)
            {
                Console.WriteLine(a + b);
                Console.WriteLine(a-b);
                Console.WriteLine(a*b);
                Console.WriteLine(a/b);
            }
            else
            {

                {
                    Console.WriteLine("a is less than b");
                }
            }

            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(f);
        }
    }
} 