using System;
using System.Collections.Generic;
using System.Linq;

/*class Atividade1_2{
    static void Main(){
        List <string> nomes = new List<string>();

        for (int i = 0; i < 5; i++){
            
            Console.WriteLine($"Digite o {i+1}º nome");
            nomes.Add(new string(Console.ReadLine()));
        }

        Console.WriteLine("\nLista de Nomes:");
        foreach (string nome  in nomes)
        {
            Console.WriteLine(nome);
        }

        Console.WriteLine("Insira o nome que deja pesquisar na lista");{
            string pesquisaNome = Console.ReadLine();
            var nameresult = nomes.Where(p => p.ToLower().Contains(pesquisaNome));
            if(nameresult != null){
                Console.WriteLine("Nome Encontrado na Lista");
            }else{
                Console.WriteLine("Nome Não encontrado");
            }
        }
    }
}*/