// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Clinic{

//     static void Main(){
//         Queue<string> patient = new Queue<string>();
//          while (true)
//         {
//           Console.WriteLine("====================================");
//           Console.WriteLine("1 --------------- Adicionar Paciente");
//           Console.WriteLine("2 ------------------ Chamar Paciente");
//           Console.WriteLine("3 ------------------ Proximo da fila");
//           Console.WriteLine("4 ----------------- LIstar Pacientes");
//           Console.WriteLine("5 ----------------------------- Sair");
//           Console.WriteLine("====================================");
 
//           string select = Console.ReadLine();
 
//           switch (select){
//               case "1":
//               Console.WriteLine("Digite o Nome do Paciente:");
//               string t = Console.ReadLine();
//               patient.Enqueue(t);
//               break;
//               case "2":
//               if (patient.Count() < 0){
//                 Console.WriteLine($"Chmanado: {patient.Dequeue()}");
//               }else{
//                 Console.WriteLine("Nenhum Pacinete Registrado");
//               }
//               break;
//               case "3":
//               if(patient.Count() < 0 null){
//                 Console.WriteLine($"Proximo Paciente: {patient.Peek()}");
//               }else{
//                 Console.WriteLine("Nenhum Pacinete Registrado");
//               }
//               break;
//               case "4":
//               foreach(var i in patient){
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
//     }
