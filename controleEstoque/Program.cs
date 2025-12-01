using System;

class Program
{
    static void Main()
    {
        const int MAX = 10;
        string[] produtos = new string[MAX];
        int[] quantidades = new int[MAX];
        int quantidadeProdutos = 0;
        int opcao;

        do
        {
            Console.WriteLine("Controle de Estoque");
            Console.WriteLine("1 - Adicionar Produto");
            Console.WriteLine("2 - Remover Produto");
            Console.WriteLine("3 - Listar Produtos");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                if (quantidadeProdutos < MAX)
                {
                    Console.Write("Digite o nome do produto: ");
                    string produto = Console.ReadLine();

                    Console.Write("Digite a quantidade a adicionar: ");
                    int quantidade = int.Parse(Console.ReadLine());

                    produtos[quantidadeProdutos] = produto;
                    quantidades[quantidadeProdutos] = quantidade; 
                    quantidadeProdutos++;

                    Console.WriteLine("Produto adicionado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Estoque cheio! Não é possível adicionar mais produtos.");
                }
            }
            else if (opcao == 2)
            {
                Console.Write("Digite o nome do produto a remover: ");
                string produtoRemover = Console.ReadLine();
                bool encontrado = false;

                for (int i = 0; i < quantidadeProdutos; i++)
                {
                    if (produtos[i] == produtoRemover)
                    {
                        encontrado = true;
                        for (int j = i; j < quantidadeProdutos - 1; j++)
                        {
                            produtos[j] = produtos[j + 1];
                            quantidades[j] = quantidades[j + 1];
                        }
                        quantidadeProdutos--;
                        Console.WriteLine("Produto removido com sucesso!");
                        break;
                    }
                }
                if (!encontrado)
                {
                    Console.WriteLine("Produto não encontrado no estoque.");
                }
            }
            else if (opcao == 3)
            {
                Console.WriteLine("Produtos no Estoque:");
                for (int i = 0; i < quantidadeProdutos; i++)
                {
                    Console.WriteLine($"- {produtos[i]} (Quantidade: {quantidades[i]})"); 
                }
            }
            else if (opcao != 0)
            {
                Console.WriteLine("Opção inválida! Tente novamente.");
            }
        } while (opcao != 0);

        Console.WriteLine("Encerrando o programa. Até mais!");
    }
}