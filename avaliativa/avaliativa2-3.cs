/*Crie um programa em C# que permita ao usuário gerenciar uma lista de tarefas. O
programa deve:
1. Permitir adicionar uma nova tarefa à lista.
2. Listar todas as tarefas adicionadas.
3. Permitir remover uma tarefa pelo índice.
4. Sair do programa quando o usuário desejar.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;

/*class Atividade2_3{
    static void Main(){

        List<string> tarefas = new List<string>();

        while(true){
            Console.WriteLine("Selecione a Opção desejada:");
            Console.WriteLine("[1] Adicionar tarefa");
            Console.WriteLine("[2] Remover tarefa");
            Console.WriteLine("[3] Exibir tarefas");
            Console.WriteLine("[4] Sair");

            string opcao = Console.ReadLine();

            switch(opcao){
                case "1":
                Console.WriteLine("Insira a Tarefa:");
                tarefas.Add(Console.ReadLine());
                break;

                case "2":
                Console.WriteLine("Digite o valor do indice da tarefa a ser excluida");
                int indicedel = int.Parse(Console.ReadLine());
                indicedel -= 1;
                if (indicedel >= 0 && indicedel < tarefas.Count)
                {
                    tarefas.RemoveAt(indicedel);
                    Console.WriteLine("Valor Excluido");
                }else
                {
                    Console.WriteLine("valor invalido no indice");
                }

                break;

                case "3":
                int cont = 1;
                foreach (string tarefa in tarefas)
                {
                    Console.WriteLine($"{cont}:{tarefa}");
                    cont++;
                }
                break;

                case "4":
                return;
                
                default:
                Console.WriteLine("Opção ivallida");
                break;
            }
        }

    }
}*/