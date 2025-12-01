using System;

class Program
{
    static string[] fila = new string[5];
    static int inicio = 0, fim = 0, quantidade = 0;

    static void Main()
    {
        int opcao;
        do
        {
            Console.WriteLine("\n--- Sorveteria ---");
            Console.WriteLine("1 - Adicionar cliente à fila");
            Console.WriteLine("2 - Atender próximo cliente");
            Console.WriteLine("3 - Exibir fila de clientes");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            // Aqui sem TryParse
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite o nome do cliente: ");
                    string cliente = Console.ReadLine();
                    Enfileirar(cliente);
                    break;

                case 2:
                    Desenfileirar();
                    break;

                case 3:
                    ExibirFila();
                    break;

                case 0:
                    Console.WriteLine("Encerrando o programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }

        } while (opcao != 0);
    }

    static void Enfileirar(string cliente)
    {
        if (quantidade == fila.Length)
        {
            Console.WriteLine("A fila está cheia! Não é possível adicionar mais clientes.");
        }
        else
        {
            fila[fim] = cliente;
            fim = (fim + 1) % fila.Length;
            quantidade++;
            Console.WriteLine($"{cliente} foi adicionado à fila de atendimento.");
        }
    }

    static void Desenfileirar()
    {
        if (quantidade == 0)
        {
            Console.WriteLine("A fila está vazia! Não há clientes para atender.");
        }
        else
        {
            string removido = fila[inicio];
            inicio = (inicio + 1) % fila.Length;
            quantidade--;
            Console.WriteLine($"{removido} foi atendido e removido da fila.");
        }
    }

    static void ExibirFila()
    {
        if (quantidade == 0)
        {
            Console.WriteLine("A fila está vazia.");
        }
        else
        {
            Console.WriteLine("Clientes aguardando:");
            for (int i = 0; i < quantidade; i++)
            {
                int index = (inicio + i) % fila.Length;
                Console.WriteLine($"- {fila[index]}");
            }
        }
    }
}