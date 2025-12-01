using System;
using System.Collections.Generic;

class PilhaDeTarefas
{
    private Stack<string> tarefas = new Stack<string>();
    private const int capacidadeMaxima = 5;

    public void AdicionarTarefa(string tarefa)
    {
        if (tarefas.Count >= capacidadeMaxima)
        {
            Console.WriteLine("⚠️ A pilha está cheia! Não é possível adicionar mais tarefas.");
        }
        else
        {
            tarefas.Push(tarefa);
            Console.WriteLine($"✅ Tarefa adicionada: {tarefa}");
            MostrarTopo();
        }
    }

    public void RemoverTarefa()
    {
        if (tarefas.Count == 0)
        {
            Console.WriteLine("⚠️ A pilha está vazia! Não há tarefas para remover.");
        }
        else
        {
            string removida = tarefas.Pop();
            Console.WriteLine($"🗑️ Tarefa removida: {removida}");
            MostrarTopo();
        }
    }

    public void MostrarTopo()
    {
        if (tarefas.Count > 0)
        {
            Console.WriteLine($"🔝 Próxima tarefa a resolver: {tarefas.Peek()}");
        }
        else
        {
            Console.WriteLine("📭 Nenhuma tarefa na pilha.");
        }
    }
}

class Program
{
    static void Main()
    {
        PilhaDeTarefas pilha = new PilhaDeTarefas();
        int opcao;

        do
        {
            Console.WriteLine("\n--- Menu de Tarefas ---");
            Console.WriteLine("1 - Adicionar tarefa");
            Console.WriteLine("2 - Remover tarefa");
            Console.WriteLine("3 - Mostrar tarefa do topo");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");
            
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite a descrição da tarefa: ");
                    string tarefa = Console.ReadLine();
                    pilha.AdicionarTarefa(tarefa);
                    break;
                case 2:
                    pilha.RemoverTarefa();
                    break;
                case 3:
                    pilha.MostrarTopo();
                    break;
                case 0:
                    Console.WriteLine("Encerrando o programa...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }
}