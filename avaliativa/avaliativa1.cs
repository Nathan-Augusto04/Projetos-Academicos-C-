// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Contato {
// 	public string Nome { get; set;}
// 	public string Telefone { get; set;}
// 	public string Email { get; set;}

// 	public Contato(string nome, string telefone, string email) {

// 		Nome = nome;
// 		Telefone = telefone;
// 		Email = email;
// 	}
// }

// class AtividadeA {
// 	static void Main() {
// 		List<Contato> contatos = new List<Contato>();

// 		while(true) {
// 			Console.WriteLine("\nEscolha a aC'C#o desejada:");
// 			Console.WriteLine("1 - Adicionar contato a lista");
// 			Console.WriteLine("2 - Exibir a lista de contatos");
// 			Console.WriteLine("3 - Remover contato da lista");
// 			Console.WriteLine("4 - Buscar contato na lista");
// 			Console.WriteLine("5 - Sair");

// 			string option = Console.ReadLine();

// 			switch(option) {
// 			case "1":
// 				Console.WriteLine("Digite o nome do Contato:");
// 				string nome = Console.ReadLine().ToLower();
// 				Console.WriteLine("Digite o E-Mail do Contato:");
// 				string email = Console.ReadLine();
// 				Console.WriteLine("Digite o telefone da Pessoa(sC3 numeros):");
// 				string telefone = Console.ReadLine();
// 				if(telefone.Any(c =>!char.IsDigit(c))) {
// 					Console.WriteLine("telefone Invalido,Por favor tente novamente,so numeros permitiC'C#o");
// 					continue;
// 				}

// 				contatos.Add(new Contato(nome,telefone,email));
// 				break;

// 			case "2":

// 				Console.WriteLine("\nLista de Contatos:");
// 				foreach(Contato contato in contatos) {
// 					Console.WriteLine($"Nome: {contato.Nome}, \nTelefone: {contato.Telefone}, \n E-mail: {contato.Email}");
// 				}
// 				break;

// 			case "3":
// 				Console.WriteLine("Digite o nome do contato a ser removido:");
// 				string pesquisaRemover = Console.ReadLine().ToLower();
// 				var resultadoRemover = contatos.Where(p => p.Nome.ToLower().Contains(pesquisaRemover)).ToList();
// 				if (resultadoRemover.Any())
// 				{
// 					Console.WriteLine("Digite agora o nC:mero do contato a remover:");
// 					string entradaRemover = Console.ReadLine();

// 					var FindContact = resultadoRemover.FirstOrDefault(c => c.Telefone == entradaRemover);

// 					if (FindContact != null)
// 					{
// 						contatos.Remove(FindContact);
// 						Console.WriteLine($"O Contato {FindContact.Nome} foi removido.");
// 					}
// 					else
// 					{
// 						Console.WriteLine("NC:mero nC#o encontrado na lista.");
// 					}
// 				}
// 				else
// 				{
// 					Console.WriteLine("Nome nC#o encontrado.");
// 				}
// 				break;

// 			case "4":

// 				Console.Write("Pesquisar por(Nome/Telefone/Email): ");
// 				string tipoPesquisa = Console.ReadLine().ToLower();
// 				if(tipoPesquisa == "nome") {
// 					Console.Write("Digite o nome: ");
// 					string nomePesquisa = Console.ReadLine();
// 					var resultadoNome = contatos.Where(p => p.Nome.ToLower().Contains(nomePesquisa.ToLower()));
// 					foreach(var contato in resultadoNome) {
// 						Console.WriteLine($"Nome: {contato.Nome} ,\n Telefone: {contato.Telefone}, \n E-mail: {contato.Email} \n\n");
// 					}
// 				} else if(tipoPesquisa == "telefone") {
// 					Console.Write("Digite o telefone: ");
// 					string telefonePesquisa = Console.ReadLine();
// 					var resultadoFone = contatos.Where(p => p.Telefone.Contains(telefonePesquisa)).ToList();
// 					if (resultadoFone.Any())
// 					{
// 						foreach (var contato in resultadoFone)
// 						{
// 							Console.WriteLine($"Nome: {contato.Nome}, Telefone: {contato.Telefone}, E-mail: {contato.Email}");
// 						}
// 					}
// 					else
// 					{
// 						Console.WriteLine("Nenhum contato encontrado com esse telefone.");
// 					}
				
				
// 			} else if(tipoPesquisa == "email") {

// 				Console.Write("Digite o email: ");
// 				string emailPesquisa = Console.ReadLine();
// 				var resultadoEmail = contatos.Where(p => p.Email.ToLower().Contains(emailPesquisa.ToLower()));
// 				foreach(var contato in resultadoEmail) {
// 					Console.WriteLine($"Nome: {contato.Nome} ,\n Telefone: {contato.Telefone}, \n E-mail: {contato.Email} \n\n");
// 				}
// 			} else {
// 				Console.WriteLine("OpC'C#o de pesquisa invalida");
// 			}

// 			break;

// 		case "5":
// 			return; //Sair do programa
// 		default:
// 			Console.WriteLine("OpC'C#o invalida");
// 			break;
// 		}
// 	}
// }

// }