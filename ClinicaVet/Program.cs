using ClinicaVet.Services;
using System;

class Program
{
    static void Main()
    {
        var donoService = new DonoService();
        var animalService = new AnimalService();
        var consultaService = new ConsultaService();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Sistema de Clínica Veterinária");
            Console.WriteLine("1 - Cadastrar Dono");
            Console.WriteLine("2 - Cadastrar Animal");
            Console.WriteLine("3 - Marcar Consulta");
            Console.WriteLine("4 - Listar Consultas por Animal");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha: ");
            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Write("Nome do dono: ");
                    var nomeDono = Console.ReadLine()!;
                    Console.Write("Telefone: ");
                    var telefone = Console.ReadLine()!;
                    donoService.CadastrarDono(nomeDono, telefone);
                    Console.WriteLine("Dono cadastrado!");
                    break;

                case "2":
                    Console.Write("Nome do animal: ");
                    var nomeAnimal = Console.ReadLine()!;
                    Console.Write("Id do dono: ");
                    int idDono = int.Parse(Console.ReadLine()!);
                    animalService.CadastrarAnimal(nomeAnimal, idDono);
                    Console.WriteLine("Animal cadastrado!");
                    break;

                case "3":
                    Console.Write("Id do animal: ");
                    int idAnimal = int.Parse(Console.ReadLine()!);
                    Console.Write("Descrição da consulta: ");
                    var descricao = Console.ReadLine()!;
                    consultaService.MarcarConsulta(idAnimal, DateTime.Now, descricao);
                    Console.WriteLine("Consulta marcada!");
                    break;

                case "4":
                    Console.Write("Id do animal: ");
                    int idA = int.Parse(Console.ReadLine()!);
                    var consultas = consultaService.ListarPorAnimal(idA);
                    Console.WriteLine("Consultas:");
                    foreach (var c in consultas)
                        Console.WriteLine($"{c.Data}: {c.Descricao}");
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();
        }
    }
}
