using System;

class Program
{
    static void Main()
    {
        const int MAX = 5;
        double[] notas = new double[MAX];
        int quantidadeNotas = 0;
        int opcao;

        do
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1 - Inserir nota");
            Console.WriteLine("2 - Remover nota");
            Console.WriteLine("3 - Calcular média");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                if (quantidadeNotas < MAX)
                {
                    Console.Write("Digite a nota: ");
                    double novaNota = double.Parse(Console.ReadLine());
                    notas[quantidadeNotas] = novaNota;
                    quantidadeNotas++;
                    Console.WriteLine("Nota inserida com sucesso.");
                }
                else
                {
                    Console.WriteLine("Capacidade máxima de notas atingida.");
                }
            }
            else if (opcao == 2)
            {
                Console.Write("Digite a nota que deseja remover: ");
                double notaARemover = double.Parse(Console.ReadLine());
                bool encontrada = false;

                for (int i = 0; i < quantidadeNotas; i++)
                {
                    if (notas[i] == notaARemover)
                    {
                        encontrada = true;
                        for (int j = i; j < quantidadeNotas - 1; j++)
                        {
                            notas[j] = notas[j + 1];
                        }
                        quantidadeNotas--;
                        Console.WriteLine("Nota removida com sucesso.");
                        break;
                    }
                }
                if (!encontrada)
                {
                    Console.WriteLine("Nota não encontrada.");
                }
            }
            else if (opcao == 3)
            {
                if (quantidadeNotas > 0)
                {
                    double soma = 0;
                    for (int i = 0; i < quantidadeNotas; i++)
                    {
                        soma += notas[i];
                    }
                    double media = soma / quantidadeNotas;
                    Console.WriteLine($"A média das notas é: {media:F2}");
                }
                else
                {
                    Console.WriteLine("Nenhuma nota disponível para calcular a média.");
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