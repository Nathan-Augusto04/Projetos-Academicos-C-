using System;
using System.Collections.Generic;
using System.Linq;

class Exercice7
{

    static void Main()
    {
        while (true)
        {
            
            Dictionary<string,string> tradutor = new Dictionary<string,string>();

            Console.WriteLine("===============================");
            Console.WriteLine("1 ---------- Adicionar tradução");
            Console.WriteLine("2 -------------- Traduzir p/ En");
            Console.WriteLine("3 ------------ Remover Tradução");
            Console.WriteLine("4 ------------ Exibir traduções");
            Console.WriteLine("5 ------------------------ Sair");
            Console.WriteLine("===============================");

            string select = Console.ReadLine();
            switch (select)
            {
                case "1":
                    Console.WriteLine("Digite a palavra em português");
                    string pt = Console.ReadLine();
                    Console.WriteLine("Digite a tradução em inglês");
                    string en = Console.ReadLine();
                    tradutor.Add(pt, en);
                    
                    break;
                case "2":
                    Console.WriteLine("Digite uma palavra para tradução");
                    string translate = Console.ReadLine();
                    if  (tradutor.ContainsKey(translate))
                    {
                        string a = tradutor[translate];
                            Console.WriteLine($"{translate}:{a}");
                        }
                        else
                        {
                            Console.WriteLine("tradução nao registrada");
                        }
                    break;

                    case "3":
                    Console.WriteLine("Digite uma palavra para exclusão");
                    string exclude = Console.ReadLine();
                    if  (tradutor.ContainsKey(exclude))
                    {
                            tradutor.Remove(exclude);

                            Console.WriteLine($"Exclusão bem sucedida");
                        }
                        else
                        {
                            Console.WriteLine("tradução nao registrada");
                        }
                    
                    break;
                case "4":
                    foreach (var s in tradutor)
                    {
                        Console.WriteLine($"palavra{s.Key}, tradução{s.Value}");
                    }
                    break;
                case "5":
                    return;
          }
        }
    }
}