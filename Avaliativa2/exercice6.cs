// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Exercice6
// {

//     static void Main()
//     {
//         while (true)
//         {
            
//             Dictionary<int,string> Produtos = new Dictionary<int,string>();

//             Console.WriteLine("===============================");
//             Console.WriteLine("1 ----------- Adicionar Produto");
//             Console.WriteLine("2 ------------ Pesquisar codigo");
//             Console.WriteLine("3 ---------------- Exibir Lista");
//             Console.WriteLine("4 ------------------------ Sair");
//             Console.WriteLine("===============================");

//             string select = Console.ReadLine();
//             switch (select)
//             {
//                 case "1":
//                     Console.WriteLine("Digite qual o codigo do produto");
//                     if (int.TryParse(Console.ReadLine(), out int codigo))
//                     {
//                         Console.WriteLine("Digite o Nome do Produto");
//                         string produto = Console.ReadLine();

//                         Produtos.Add(codigo, produto);

//                     }
//                     else
//                     {
//                         Console.WriteLine("O codigo digitado nao é um número");
//                     }
//                     break;
//                 case "2":
//                     Console.WriteLine("Digite um codigo para pesquisa");
//                     if (int.TryParse(Console.ReadLine(), out int search))
//                     {
//                         if (Produtos.ContainsKey(search))
//                         {
//                             string a = Produtos[search];
//                             Console.WriteLine($"Produto:{a}");
//                         }
//                         else
//                         {
//                             Console.WriteLine("Produto nao registrado");
//                         }

//                     }
//                     else
//                     {
//                         Console.WriteLine("O codigo digitado nao é um número");
//                     }
//                     break;
//                 case "3":
//                     foreach (var s in Produtos)
//                     {
//                         Console.WriteLine($"Codigo{s.Key}, Produto{s.Value}");
//                     }
//                     break;
//                 case "4":
//                     return;
//           }
//         }
//     }
// }