// using System;
// using System.Collections.Generic;
// using System.Linq;


// class Pilha3{
//     static void Main(){
//         Stack <int> Pilha1 = new Stack<int>();
//         Stack <int> Pilha2 = new Stack<int>();

//        for (int i = 0; i < 5; i++)
//        {
//          Pilha1.Push(i);
//        }
//        for (int i = 0; i < 7; i++)
//        {
//          Pilha2.Push(i);
//        }

//        if(Pilha1.Count == Pilha2.Count){
//         for (int i = 0; i < Pilha1.Count; i++)
//         {
//             if(Pilha1.ElementAt(i) != Pilha2.ElementAt(i)){
//                 Console.WriteLine("Valores Diferentes");
//                 return;
//             }
//         }
//         Console.WriteLine("valore Iguais");
//        }else{
//         Console.WriteLine("Valore Diferentes");
//        }
//     }
// }