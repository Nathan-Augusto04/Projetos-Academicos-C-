// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Printins{

//     static void Main(){
//         Queue<string> print = new Queue<string>();
//         Stack<string> cancelPrint = new Stack<string>();

//          while (true)
//         {
//           Console.WriteLine("====================================");
//           Console.WriteLine("1 -------------- Adicionar Documento");
//           Console.WriteLine("2 ---------------- Iniciar Impressão");
//           Console.WriteLine("3 ------ Proximo item a ser impresso");
//           Console.WriteLine("4 -------------------- Cancelar Item");
//           Console.WriteLine("5 ------------- Reimprimir Cancelado");
//           Console.WriteLine("6 --------------- Lista de Impressão");
//           Console.WriteLine("7 ----------------------------- Sair");
//           Console.WriteLine("====================================");
 
//           string select = Console.ReadLine();
 
//           switch (select){
//               case "1":
//               Console.WriteLine("Selecione o Documento para Impressão:");
//               string t = Console.ReadLine();
//               print.Enqueue(t);
//               break;
//               case "2":
//               if (print.Count() > 0){
//                 Console.WriteLine($"Imprimindo: {print.Dequeue()}");
//               }else{
//                 Console.WriteLine("Nenhum Item para ser Impresso");
//               }
//               break;
//               case "3":
//               if(print.Count() > 0){
//                 Console.WriteLine($"Proximo Item da Fila: {print.Peek()}");
//               }else{
//                 Console.WriteLine("Nenhum Item para ser Impresso");
//               }
//               break;
//               case "4":
//               if(print.Count() > 0){
//                 cancelPrint.Push(print.Peek());
//                 Console.WriteLine($"Item Cancelado: {print.Dequeue()}");
//               }else{
//                 Console.WriteLine("Nenhum Item Para ser Impresso");
//               }
//               break;
//               case "5":
//               if(cancelPrint.Count() > 0){
//                 Console.WriteLine($"Retomando Impressão: {cancelPrint.Pop()}");
//               }else{
//                 Console.WriteLine("Nenhum Item Para ser Impresso");
//               }
//               break;
//               case "6":
//               foreach(var i in print){
//                 Console.WriteLine(i);
//               }
//               break;
//               case "7":
//               return;
//               default:
//               Console.WriteLine("Inserção invalida");
//               break;
//           }
//         }
//     }
//     }
