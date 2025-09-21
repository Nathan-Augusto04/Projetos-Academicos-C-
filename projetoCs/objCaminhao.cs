//Objeto de Registro dos caminhões carregados,Armazenando sua data e conteudo carregado
using System;
using System.Collections.Generic;
using System.Linq;

class Caminhao{

    public List<List<Carga>> Cargas { get; set; }
    public DateOnly Data { get; set; }

    public Caminhao(List<List<Carga>> cargas, DateOnly data){
        Cargas = cargas;
        Data = data;
    }
}