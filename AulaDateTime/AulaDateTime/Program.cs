using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Lista de compromissos, inicialmente vazia
        List<Agenda> compromissos = new List<Agenda>();

        while (true)
        {
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("1 - Adicionar compromisso");
            Console.WriteLine("2 - Ver compromissos");
            Console.WriteLine("3 - Sair");
            Console.Write("Opção: ");
            string opcao = Console.ReadLine().Trim();

            if (opcao == "1")
            {
                // Adicionar compromisso
                AdicionarCompromisso(compromissos);
            }
            else if (opcao == "2")
            {
                // Exibir compromissos
                ExibirCompromissos(compromissos);
            }
            else if (opcao == "3")
            {
                // Sair
                break;
            }
            else
            {
                Console.WriteLine("Opção inválida! Tente novamente.");
            }
        }
    }

    // Método para adicionar um compromisso
    static void AdicionarCompromisso(List<Agenda> compromissos)
    {
        try
        {
            Console.WriteLine("\nDigite a descrição do compromisso:");
            string descricao = Console.ReadLine().Trim();

            Console.WriteLine("Digite a data do compromisso (dd/MM/yyyy):");
            string dataInput = Console.ReadLine().Trim();
            DateTime dataCompromisso = DateTime.ParseExact(dataInput, "dd/MM/yyyy", null);

            Console.WriteLine("Digite a hora do compromisso (HH:mm):");
            string horaInput = Console.ReadLine().Trim();
            DateTime horaCompromisso = DateTime.ParseExact(horaInput, "HH:mm", null);

            Console.WriteLine("Digite o fuso horário (ex: UTC-3, UTC+1):");
            string fusoHorario = Console.ReadLine().Trim();

            // Criando o compromisso
            Agenda compromisso = new Agenda
            {
                DataHora = new DateTime(dataCompromisso.Year, dataCompromisso.Month, dataCompromisso.Day, horaCompromisso.Hour, horaCompromisso.Minute, 0),
                FusoHorario = fusoHorario,
                Descricao = descricao
            };

            compromissos.Add(compromisso);
            Console.WriteLine("\nCompromisso adicionado com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro ao adicionar compromisso: " + ex.Message);
        }
    }

    // Método para exibir os compromissos
    static void ExibirCompromissos(List<Agenda> compromissos)
    {
        if (compromissos.Count == 0)
        {
            Console.WriteLine("Não há compromissos agendados.");
            return;
        }

        Console.WriteLine("\nCompromissos agendados:");

        foreach (var compromisso in compromissos)
        {
            Console.WriteLine($"{compromisso.Descricao} - {compromisso.DataHora.ToString("dd/MM/yyyy HH:mm")} ({compromisso.FusoHorario})");
        }

        Console.WriteLine(); // Apenas para uma linha de espaçamento
    }
}

// Classe para representar a agenda
class Agenda
{
    public DateTime DataHora { get; set; }
    public string FusoHorario { get; set; }
    public string Descricao { get; set; }
}