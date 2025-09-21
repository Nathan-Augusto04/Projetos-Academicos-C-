// using System;
// using System.Collections.Generic;

// class pilha2
// {
//     static void Main(){
        
//         Stack<char> stack = new Stack<char>();

//         //Inserção de Valores

//         Console.WriteLine("Digite um nome para inverter");
//         string nome = Console.ReadLine();

//         for (int i = 0; i < nome.Length; i++)
//         {
//             stack.Push(nome[i]);
//         }

//         string emon = string.Concat(stack);

//         if(nome == emon){
//             Console.WriteLine("A palavra digitada por vossa senhoria,se trata de um elemento do vocabulario\n cuja iversão resulta na mesmo elemento origialmente referenciado.\n");
//         }else{
//             Console.WriteLine("A palavra digitada por vos,nao se conjuga por um elemento que apresenta\n a mesma composição ortografica ao sofrer reversão de seus componentes do construção vocabularial.\n");
//         }

//         Console.WriteLine($"Palavra Invertida:{emon}");

//     }
// }