// using System;
// using System.Collections.Generic;
// using System.Linq;

// class MarketList{


//     static List<Mlist> market = new List<Mlist>();

//     static void Main(){
//        while (true)
//        {
//          Console.WriteLine("===============================");
//          Console.WriteLine("1 -------------- Adicionar Item");
//          Console.WriteLine("2 ---------------- Remover Item");
//          Console.WriteLine("3 ------ Exibir Alfabeticamente");
//          Console.WriteLine("4 ---------------- Exibir Lista");
//          Console.WriteLine("5 ------------------------ Sair");
//          Console.WriteLine("===============================");
 
//          string select = Console.ReadLine();
 
//          switch (select){
//              case "1":
//              adicionarItem();
//              break;
//              case "2":
//              removerItem();
//              break;
//              case "3":
//              exibirAlpha();
//              break;
//              case "4":
//              MostrarLista();
//              break;
//              case "5":
//              return;
//              default:
//              Console.WriteLine("Inserção invalida");
//              break;
//          }
//        }
//     }

//     static void adicionarItem(){

//         string item = "";
//         float preco = 0;
//         int qtd = 0;
//                while(true){
//             Console.WriteLine("Digite o Item a ser adicionado:");
//             item = Console.ReadLine();
//             var verifica = market.FirstOrDefault(p => p.Item.Equals(item)); 
//             if(verifica != null){
//                 Console.WriteLine("O item ja esta na lista!");
//             }else{
//                 Console.WriteLine("Digite o preco do Item:");
//                 preco = float.Parse(Console.ReadLine());
//                 Console.WriteLine("Digite a quantidade desejada:");
//                 qtd =int.Parse(Console.ReadLine());
//                 break;
//             }
//         }

//         market.Add(new Mlist(item,preco,qtd));
//     }

//     static void removerItem(){

//         Console.WriteLine("Digite o Nome do Item a ser removido");
//         string searchItem = Console.ReadLine();
//         var resultSeach = market.FirstOrDefault(p => p.Item.Equals(searchItem));
//         if(resultSeach != null){
//             market.Remove(resultSeach);
//             Console.WriteLine("Item Removida!");
//         }else{
//             Console.WriteLine("Item Não Encontrado");
//         }
//     }

//     static void exibirAlpha(){
//         List<Mlist> alphaMlist = market.OrderBy(p => p.Item).ToList();

//         foreach(var display in alphaMlist){
//             Console.WriteLine($"Tarefa:{display.Item} \n Preço: {display.Preco} \n Qtd:{display.Qtd}");
//         }

         
//     }


//     static void MostrarLista(){
//         foreach(var display in market){
//             Console.WriteLine($"Item:{display.Item}\nPreço: {display.Preco}\nQtd: {display.Qtd}");
//         }
//     }

// }
