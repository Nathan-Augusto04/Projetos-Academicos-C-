using System;
using System.Collections.Generic;
using System.Linq;

class Programa{


    static List<Aluno> Alunos = new List<Aluno>();
    static void Main(){
    while(true){
    
            Console.WriteLine("======================");
            Console.WriteLine("1 ---- Cadastrar Aluno");
            Console.WriteLine("2 ---- Pesquisar Notas");
            Console.WriteLine("3 ---- Pesquisar Idade");
            Console.WriteLine("4 -------- Gerar Média");
            Console.WriteLine("5 ---- Imprimir Alunos");
            Console.WriteLine("6 ------ Imprimir Soma");
            Console.WriteLine("7 --------------- Sair");
            Console.WriteLine("======================");

            switch(Console.ReadLine()){
                case"1":
                Cadastro();
                break;
                case"2":
                PesquisaNotas();
                break;
                case"3":
                PesquisaIdade();
                break;
                case"4":
                Media();
                break;
                case"5":
                ImprimirAluno();
                break;
                case"6":
                Console.WriteLine($"A Soma das notas dos Alunos é: {Soma()}");
                break;
                case"7":
                return;
                default:
                Console.WriteLine("Invalido");
                break;
            }
    
        }
    }

    static void Cadastro(){
        Console.WriteLine("Digite o Nome Do aluno a ser cadastrado");
        string nome = Console.ReadLine();
        Console.WriteLine("Digite a Idade do aluno a ser cadastrado");
        int idade = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite a Nota do Aluno");
        float nota = float.Parse(Console.ReadLine());

        Alunos.Add(new (nome, nota, idade));
    }

    static void PesquisaNotas(){
        Console.WriteLine("Digite a Nota para servir de referencia a Pesquisa");
        if(float.TryParse(Console.ReadLine(), out float notapes)){
            var resultnota = Alunos.Where(p => p.Nota == notapes).ToList();
            foreach(var pesnota in resultnota){
                Console.WriteLine("Resultado da Pesquisa:");
                Console.WriteLine($"Nome: {pesnota.Nome}\n Idade:{pesnota.Idade}\n Nota:{pesnota.Nota}\n\n");
            }
        }else{
            Console.WriteLine("Valor Invalido");
        }

    }

    static void PesquisaIdade(){
        Console.WriteLine("Digite a Idade para servir de referencia a Pesquisa");
        if(int.TryParse(Console.ReadLine(), out int idadepes)){
            var resultidade = Alunos.Where(p => p.Idade == idadepes).ToList();
            foreach(var pesidade in resultidade){
                Console.WriteLine("Resultado da Pesquisa:");
                Console.WriteLine($"Nome: {pesidade.Nome}\n Idade:{pesidade.Idade}\n Nota:{pesidade.Nota}\n\n");
            }
        }else{
            Console.WriteLine("Valor Invalido");
        }
    }

    static void Media(){
    float Media = Soma()/Alunos.Count();
    Console.WriteLine($"O vlor da media dos Alunos é: {Media}");
    }

    static void ImprimirAluno(){
        foreach(var aluno in Alunos){
            Console.WriteLine("Alunos:");
            Console.Write($"Nome:{aluno.Nome},\n Idade: {aluno.Idade},\n Nota{aluno.Nota}\n\n");
        }
    }

    static float Soma(){
        float soma=0;
        foreach(var somaalu in Alunos){
            soma += somaalu.Nota;
        }
        return soma;
    }

}