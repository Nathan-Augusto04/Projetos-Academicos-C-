using System;
using System.Collections.Generic;
using System.Linq;

// Classe principal do projeto
class Projeto1
{
    // Método principal que inicia o programa
    static void Main()
    {
        // Lista para armazenar objetos do tipo Carga
        List<Carga> cargas = new List<Carga>();
        // Lista para armazenar objetos do tipo Caminhao
        List<Caminhao> truck = new List<Caminhao>();

        // Loop principal do menu
        while (true)
        {
            // Exibe o menu de opções para o usuário
            Console.WriteLine("========================");
            Console.WriteLine("Escolha a Opção desejada");
            Console.WriteLine("1-----------Montar Carga");
            Console.WriteLine("2----------Remover Carga");
            Console.WriteLine("3-------------Ver Cargas");
            Console.WriteLine("4-------------------Sair");
            Console.WriteLine("========================");

            var select = Console.ReadLine(); // Recebe a opção do usuário

            switch (select)
            {
                case "1":
                    // Opção para montar uma nova carga
                    List<List<Carga>> lstcargas = new List<List<Carga>>(); // Lista de listas de cargas

                    Console.WriteLine("insira a Data da carga(dd/mm/aaaa):");
                    string strData = Console.ReadLine(); // Recebe a data da carga
                    bool dtcheck = DateOnly.TryParse(strData, out DateOnly datah); // Valida a data
                    if (!dtcheck)
                    {
                        Console.WriteLine("data invalida");
                        continue; // Volta ao menu principal se a data for inválida
                    }

                    bool make = true;
                    do
                    {
                        // Menu secundário para manipular listas de itens da carga
                        Console.WriteLine("=============================================");
                        Console.WriteLine("1-------Adicionar nova lista de itens a carga");
                        Console.WriteLine("2----------Removernova lista de itens a carga");
                        Console.WriteLine("3-----------------------------------Ver itens");
                        Console.WriteLine("4-----------------------------------Finalizar");
                        Console.WriteLine("=============================================");

                        var select2 = Console.ReadLine(); // Recebe opção do submenu
                        switch (select2)
                        {
                            case "1":
                                // Adiciona uma nova lista de itens à carga
                                var newcarga = new List<Carga>();
                                lstcargas.Add(newcarga);

                                bool additens = true;
                                while (additens)
                                {
                                    // Adiciona itens à lista de carga
                                    Console.WriteLine("Digite o nome do item a ser carregado:");
                                    string itemName = Console.ReadLine().ToLower();
                                    Console.WriteLine("Digite a Quantidade a ser carrregada:");
                                    if (int.TryParse(Console.ReadLine(), out int qtdItem))
                                    {
                                        newcarga.Add(new Carga(itemName, qtdItem)); // Adiciona item
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalido");
                                    }

                                    Console.WriteLine("Adicinar mais um item a carga?(s/n)");
                                    if (Console.ReadLine().ToLower() != "s")
                                    {
                                        additens = false; // Sai do loop de adição de itens
                                    }
                                }
                                break;

                            case "2":
                                // Remove uma lista de itens da carga
                                int cont1 = 1;

                                Console.WriteLine("Listas de cargas:");
                                foreach (var carga in lstcargas)
                                {
                                    Console.WriteLine($"{cont1}:Lista {cont1} com {carga.Count} itens");
                                    cont1++;
                                }

                                Console.WriteLine("Digite o indice da Carga a ser Removida:");
                                bool indelchk = int.TryParse(Console.ReadLine(), out int indel);
                                indel -= 1;
                                if (indelchk && indel >= 0 && indel < cargas.Count)
                                {
                                    cargas.RemoveAt(indel); // Remove a lista selecionada
                                    Console.WriteLine("Lista excluida");
                                }
                                else
                                {
                                    Console.WriteLine("Valor Invalido");
                                }
                                break;

                            case "3":
                                // Visualiza os itens de uma lista de carga
                                Console.WriteLine("Selecione a Lista de (1 a {0}) para visualização", lstcargas.Count);

                                if (int.TryParse(Console.ReadLine(), out int viewlst) && viewlst > 0 && viewlst <= lstcargas.Count)
                                {
                                    int cont2 = 1;
                                    foreach (var carga in lstcargas[viewlst -= 1])
                                    {
                                        Console.WriteLine($"{cont2}: {carga.Item}===={carga.Qtd}");
                                        cont2++;
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalido");
                                }
                                break;

                            case "4":
                                // Finaliza a montagem da carga
                                Console.WriteLine("Finalizada");
                                make = false;
                                break;

                            default:
                                Console.WriteLine("Ivalido, tente novamente");
                                break;
                        }
                    } while (make == true);
                    // Adiciona o caminhão com as cargas e data informada
                    truck.Add(new Caminhao(lstcargas, datah));
                    break;
                case "2":
                    // Remove uma carga (caminhão) da lista
                    Console.WriteLine("lista de Cargas");
                    int contdel = 1;
                    foreach (var caminhao in truck)
                    {
                        Console.WriteLine($"{contdel}: {caminhao.Data}");
                        contdel++;
                    }

                    Console.WriteLine("Digite o indice da carga a ser removida");
                    bool indelcarchk = int.TryParse(Console.ReadLine(), out int indelcar);
                    if (indelcarchk && indelcar >= 0 && indelcar < truck.Count)
                    {
                        truck.RemoveAt(indelcar -= 1); // Remove o caminhão selecionado
                        Console.WriteLine("Carga Removida");
                    }
                    break;
                case "3":
                    // Visualiza as cargas (caminhões) cadastrados
                    int cont = 1;
                    foreach (var caminhao in truck)
                    {
                        Console.WriteLine($"{cont}: {caminhao.Data}");
                        cont++;
                    }

                    Console.WriteLine("Digite o indice para selecionar a carga:");
                    bool inprochk = int.TryParse(Console.ReadLine(), out int inpro);
                    inpro -= 1;
                    if (inprochk && inpro >= 0 && inpro < truck.Count)
                    {
                        var restruck = truck[inpro];
                        Console.WriteLine($"Data: {restruck.Data}");
                        foreach (var trucks in restruck.Cargas)
                        {
                            int cont1 = 1;
                            Console.WriteLine("Itens da carga:");
                            foreach (var carga in trucks)
                            {
                                Console.WriteLine($"{cont1}: {carga.Item}======={carga.Qtd}");
                                cont1++;
                            }
                        }
                    }
                    break;
                case "4":
                    // Sai do programa
                    Console.WriteLine("See Ya!!");
                    return;

                default:
                    // Opção inválida do menu principal
                    Console.WriteLine("Ivalido, tente novamente");
                    break;
            }
        }
    }
}