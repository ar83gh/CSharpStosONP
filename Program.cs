using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ONP
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Stack<int> stos = new Stack<int>();

            Console.WriteLine("Podaj działanie matematyczne w notacji ONP (mp. 3 4 + 2 *)");

            string odp = Console.ReadLine();


            //tokenizacja działania matematycznego (rozbicie na tokeny tj. elementy)
            string[] tokeny = odp.Split(' ');

            foreach(var t in tokeny)
            {
                if (int.TryParse(t, out int tInt))
                {
                    stos.Push(tInt);
                }
                else
                {
                    int a = stos.Pop();
                    int b = stos.Pop();

                    switch (t)
                    {
                        case "*":
                            stos.Push(a * b);
                            break;

                        case "+":
                            stos.Push(a + b);
                            break;

                        case "/":
                            stos.Push(a / b);
                            break;

                        case "-":
                            stos.Push(a - b);
                            break;
                    }
                }
            }

            Console.WriteLine($"Wynik {stos.Pop()}");

        }
    }
}
