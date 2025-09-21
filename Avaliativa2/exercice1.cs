// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Tasker{

//     static List<Tasks> tasking = new List<Tasks>();

//     static void Main(){
//        while (true)
//        {
//          Console.WriteLine("===============================");
//          Console.WriteLine("1 ------------ Adicionar Tarefa");
//          Console.WriteLine("2 -------------- Remover Tarefa");
//          Console.WriteLine("3 ------ Exibir Alfabeticamente");
//          Console.WriteLine("4 ---------- Números de Tarefas");
//          Console.WriteLine("5 ------------------------ Sair");
//          Console.WriteLine("===============================");
 
//          string select = Console.ReadLine();
 
//          switch (select){
//              case "1":
//              adicionarTarefa();
//              break;
//              case "2":
//              removerTarefa();
//              break;
//              case "3":
//              exibirAlpha();
//              break;
//              case "4":
//              taskNumber();
//              break;
//              case "5":
//              return;
//              default:
//              Console.WriteLine("Inserção invalida");
//              break;
//          }
//        }
//     }

//     static void adicionarTarefa(){
//         Console.WriteLine("Digite qual a Tarefa");
//         string Tarefa = Console.ReadLine();
//         Console.WriteLine("Insira a descrição da Tarefa");
//         string Descricao = Console.ReadLine();

//         tasking.Add(new Tasks(Tarefa, Descricao));
//     }

//     static void removerTarefa(){

//         Console.WriteLine("Digite o Nome da Tarefa a ser removida");
//         string searchTask = Console.ReadLine();
//         var resultSeach = tasking.FirstOrDefault(p => p.Task.Equals(searchTask));
//         if(resultSeach != null){
//             tasking.Remove(resultSeach);
//             Console.WriteLine("Tarefa Removida!");
//         }else{
//             Console.WriteLine("Tarefa Não Encontrada");
//         }
//     }

//     static void exibirAlpha(){
//         List<Tasks> alphaTasks = tasking.OrderBy(p => p.Task).ToList();

//         foreach(var display in alphaTasks){
//             Console.WriteLine($"Tarefa:{display.Task} \n Descrição: {display.Description}");
//         }

         
//     }

//     static void taskNumber(){
//         int taskNum = tasking.Count();
//         Console.WriteLine($"Exiatem cerca de {taskNum} tarefas Registradas");
//     }
// }