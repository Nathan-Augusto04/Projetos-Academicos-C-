// using System;
// using System.Collections.Generic;
// using System.Linq;

// class WebStack{

//     static void Main(){

//         Stack<string> Url = new Stack<string>();
//         Stack<string> urlHist = new Stack<string>();

//         while (true)
//         {
//           Console.WriteLine("====================================");
//           Console.WriteLine("1 - Visitar Uma Pagina(Digite a Url)");
//           Console.WriteLine("2 -------------------- Voltar Pagina");
//           Console.WriteLine("3 --------------------- Pagina Atual");
//           Console.WriteLine("4 ------------------------ Historico");
//           Console.WriteLine("5 ----------------------------- Sair");
//           Console.WriteLine("====================================");
 
//           string select = Console.ReadLine();
 
//           switch (select){
//               case "1":
//               Console.WriteLine("Digite a url do Site:");
//               string t = Console.ReadLine();
//               Url.Push(t);
//               urlHist.Push(t);
//               break;
//               case "2":
//               if (Url != null){
//                 Url.Pop();
//                 Console.WriteLine($"Voltando Para: {Url.Peek()}");
//               }
//               break;
//               case "3":
//               if(Url != null){
//                 Console.WriteLine($"Pagina Atual{Url.Peek()}");
//               }else{
//                 Console.WriteLine("Nenhuma Pagina Carregada");
//               }
//               break;
//               case "4":
//               foreach(var i in urlHist){
//                 Console.WriteLine(i);
//               }
//               break;
//               case "5":
//               return;
//               default:
//               Console.WriteLine("Inserção invalida");
//               break;
//           }
//         }
//     }
// }