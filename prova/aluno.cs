using System;
using System.Collections.Generic; 
using System.Linq;

class Aluno{

    public string Nome {get; set;}
    public float Nota {get; set;}
    public int Idade {get; set;}

    public Aluno (string nome, float nota,int idade){
        Nome = nome;
        Nota = nota;
        Idade = idade;
    }
}

