// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Notas
// {

//     static void Main()
//     {

//         Dictionary<string, Aluno> alunos = new Dictionary<string, Aluno>();
//         while (true)
//         {

//             Console.WriteLine("|=======================|");
//             Console.WriteLine("|1 ----------- Cadastrar|");
//             Console.WriteLine("|2 -------------- Buscar|");
//             Console.WriteLine("|3 ------------- Excluir|");
//             Console.WriteLine("|4 ---------------- Sair|");
//             Console.WriteLine("|=======================|");

//             string select = Console.ReadLine();

//             switch(select){
//                 case"1":

//                 string id = "";
//                 string nome = "";
//                 float nota = 0;
//                 while (true)
//                 { 

//                     Console.WriteLine("Digite o id do Aluno:");
//                     id = Console.ReadLine();
//                     if (alunos.ContainsKey(id)){
//                         Console.WriteLine("O id ja esta cadastrado!!!");
                        
//                     }else{
//                         Console.WriteLine("Digite o Nome do aluno:");
//                         nome = Console.ReadLine();
//                         Console.WriteLine("Digite a Nota do Aluno:");
//                         nota = float.Parse(Console.ReadLine());
//                         break;
//                     }
                    
//                 }
//                 alunos.Add(id, new Aluno(nome,nota));
//                 break;
//                 case"2":

//                 Console.WriteLine("Digite o id para consulta:");
//                 string search = Console.ReadLine();

//                 if (alunos.ContainsKey(search)){
//                     Aluno s = alunos[search];
//                     Console.WriteLine($"Nome:{s.Nome} , Nota: {s.Nota}");
//                 }else{
//                     Console.WriteLine("Id nao encontrado!!");
//                 }
                
//                 break;
//                 case"3":

//                 foreach(var show in alunos){
//                     Console.WriteLine($"ID: {show.Key} - Nome:{show.Value.Nome} , Nota: {show.Value.Nota}");
//                 }
//                 break;
//                 case"4":
//                 return;
//                 default:
//                 Console.WriteLine("Inserção invalida");
//                 break;
//             }
//         }
//     }
// }