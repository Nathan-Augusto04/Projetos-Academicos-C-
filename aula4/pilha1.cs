// using System;
// using System.Collections.Generic;

// class Pilha1{
    
//     static void Main(){

//         Stack<int> stack = new Stack<int>();

//         //Empilhando Numeros inteiros
//         for(int i=1;i<=99999999;i++){
//             stack.Push(i);
//         }

//         //Exibindo topo da pilha
//         Console.WriteLine($"Topo da pilha: {stack.Peek()}");

//         //Desempilhando e xibindo cada elemento deixando lista vazia
//         while(stack.Count>0){
//             Console.WriteLine($"Desempilhando:{stack.Pop()}");
//             Console.WriteLine($"Desempilhando:{stack.Pop()}");
//             Console.WriteLine($"Desempilhando:{stack.Pop()}");
//         }

//         if(stack.Count==0){
//             Console.WriteLine("A pilha esta vazia");
//         }else{
//             Console.WriteLine("A pilha ainda nao esta vazia");
//         }
//     }
// }