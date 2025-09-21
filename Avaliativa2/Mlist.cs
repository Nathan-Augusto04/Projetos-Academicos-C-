using System;
using System.Collections.Generic;
using System.Linq;

class Mlist
{

    public string Item { get; set; }
    public float Preco { get; set; }
    public int Qtd { get; set; }

    public Mlist(string item, float preco, int qtd)
    {
        Item = item;
        Preco = preco;
        Qtd = qtd;
    }
}