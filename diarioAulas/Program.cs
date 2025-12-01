using System;

class Program
{
    static void Main()
    {
        const int MAX = 20;
        string[] aulas = new string[MAX];
        int quantidadeAulas = 0;
        int opcao;

        do
        {
            Console.WriteLine("\n--- DIÁRIO DE AULAS ---");
            Console.WriteLine("1. Adicionar aula");
            Console.WriteLine("2. Remover aulas");
            Console.WriteLine("3. Listar aulas");
            Console.WriteLine("4. Sair");
            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                if (quantidadeAulas < MAX)
                {
                    Console.Write("Digite o nome da aula: ");
                    string nomeAula = Console.ReadLine();
                    aulas[quantidadeAulas] = nomeAula;
                    quantidadeAulas++;
                    Console.WriteLine("Aula adicionada com sucesso!");
                }
                else
                {
                    Console.WriteLine("Capacidade máxima de aulas atingida.");
                }
            }
            else if (opcao == 2)
            {
                Console.Write("Digite o nome da aula a ser removida: ");
                string nomeAulaRemover = Console.ReadLine();
                bool aulaRemovida = false;

                for (int i = 0; i < quantidadeAulas; i++)
                {
                    if (aulas[i].Equals(nomeAulaRemover, StringComparison.OrdinalIgnoreCase))
                    {
                        for (int j = i; j < quantidadeAulas - 1; j++)
                        {
                            aulas[j] = aulas[j + 1];
                        }
                        aulas[quantidadeAulas - 1] = null;
                        quantidadeAulas--;
                        aulaRemovida = true;
                        Console.WriteLine("Aula removida com sucesso!");
                        break;
                    }
                }
                if (!aulaRemovida)
                {
                    Console.WriteLine("Aula não encontrada.");
                }
            }
            else if (opcao == 3)
            {
                Console.WriteLine("\nAulas cadastradas:");
                for (int i = 0; i < quantidadeAulas; i++)
                {
                    Console.WriteLine($"{i + 1}. {aulas[i]}");
                }
                if (quantidadeAulas == 0)
                {
                    Console.WriteLine("Nenhuma aula cadastrada.");
                }
            }
            else if (opcao != 4)
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
            }

        } while (opcao != 4);

        Console.WriteLine("Programa encerrado.");
    }
}