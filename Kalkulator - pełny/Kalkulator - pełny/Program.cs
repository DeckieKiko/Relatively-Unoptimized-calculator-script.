using System.Diagnostics.Tracing;
using System;
using System.ComponentModel.Design;

namespace calculator
{
    class Calculator
    {
        static void Main(string[] args)
        {
            int count = 0;
            double mem = 0;
            double saved = 0;
            while (true)
            {
                Console.WriteLine("Podaj liczbę lub zakończ wpisując 'koniec', lub wywołaj ją z pamięci wpisując 'call'");
                string inpNumb = Console.ReadLine();
                if (inpNumb == "koniec")
                {
                    break;
                }
                if (inpNumb == "call")
                {
                    inpNumb = Convert.ToString(saved);
                }
                while (double.TryParse(inpNumb, out double numb))
                {
                    Console.WriteLine($"Operacja nr: {count}");
                    
                    if (count > 0)
                    {
                        numb = mem;
                    }
                    Console.WriteLine("Podaj działanie (+, -, *, /, ^, root");
                    Console.WriteLine("Aby zresetować wpisz 'reset'");
                    //Console.WriteLine(mem);
                    string action = Console.ReadLine();
                    if (action == "+")
                    {
                        Console.WriteLine("Podaj drugą liczbę.");
                        string inp2Numb = Console.ReadLine();
                        if (double.TryParse(inp2Numb, out double numb2))
                        {
                            mem = numb + numb2;
                            Console.WriteLine($"{numb}+{numb2}={mem}");
                            numb = mem;
                        }
                        else { Console.WriteLine($" {action} Nie jest liczbą."); }
                    }
                    else if (action == "-")
                    {
                        Console.WriteLine("Podaj drugą liczbę.");
                        string inp2Numb = Console.ReadLine();
                        if (double.TryParse(inp2Numb, out double numb2))
                        {
                            mem = numb - numb2;
                            Console.WriteLine($"{numb}-{numb2}={mem}");
                            numb = mem;
                        }
                        else { Console.WriteLine($" {action} Nie jest liczbą."); }


                    }
                    else if (action == "*")
                    {
                        Console.WriteLine("Podaj drugą liczbę.");
                        string inp2Numb = Console.ReadLine();
                        if (double.TryParse(inp2Numb, out double numb2))
                        {
                            mem = numb * numb2;
                            Console.WriteLine($"{numb}*{numb2}={mem}");
                            numb = mem;
                        }
                        else { Console.WriteLine($" {action} Nie jest liczbą."); }
                    }
                    else if (action == "/")
                    {
                        Console.WriteLine("Podaj drugą liczbę.");
                        string inp2Numb = Console.ReadLine();
                        if (double.TryParse(inp2Numb, out double numb2) && numb2 != 0)
                        {
                            mem = numb / numb2;
                            Console.WriteLine($"{numb}/{numb2}={mem}");
                            numb = mem;
                        }
                        else if (numb2 == 0)
                        {
                            Console.WriteLine("Nie dziel przez 0");
                        }
                        else { Console.WriteLine($" {action} Nie jest liczbą."); }
                    }
                    else if (action == "^")
                    {
                        Console.WriteLine("Podaj wykładnik");
                        string inp2Numb = Console.ReadLine();
                        if (double.TryParse(inp2Numb, out double numb2))
                        {
                            mem = Math.Pow(numb, numb2);
                            Console.WriteLine($"{numb} do potęgi {numb2}={mem}");
                            numb = mem;
                        }
                        else { Console.WriteLine($" {action} Nie jest liczbą."); }

                    }
                    else if (action == "root")
                    {
                        Console.WriteLine("Podaj stopień pierwiastka");
                        string inp2Numb = Console.ReadLine();
                        if (double.TryParse(inp2Numb, out double numb2) && numb2 != 0)
                        {
                            mem = Math.Pow(numb, 1 / numb2);
                            Console.WriteLine($" pierwiastek stopnia {numb2} z {numb} to ={mem}");
                            numb = mem;
                        }
                        else if (numb2 == 0)
                        {
                            Console.WriteLine("Pojęcie niezdefiniowane, 0 nie może być stopniem");
                        }
                        else { Console.WriteLine($" {action} Nie jest liczbą."); }
                    }
                    else if (action == "reset")
                    {
                        count = 0;
                        mem = 0;
                        break;
                    }
                    else if (action == "save")
                    {
                        saved = mem;
                        Console.WriteLine(saved);
                    }
                    else { Console.WriteLine("Akcja niezdefiniowana"); }
                    count++;
                }

            }
        }
    }
}