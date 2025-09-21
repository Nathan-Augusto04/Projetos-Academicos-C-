//Objeto para armazenagem dos itensa carregados no caminhão
using System;
using System.Collections.Generic;
using System.Linq;

class Carga{

    public string Item { get; set; }
    public int Qtd { get; set; }

    public Carga(string item, int qtd){

        Item = item;
        Qtd = qtd;
    }

}