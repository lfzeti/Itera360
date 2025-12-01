using System;

class Program
{
    static void Main()
    {
        string[] nomes = new string[5];
        string[] telefones = new string[5];
        int quantidade = 0;
        int opcao = 0;

        do
        {
            Console.WriteLine("\n1 - Adicionar contato");
            Console.WriteLine("2 - Remover contato");
            Console.WriteLine("3 - Listar contatos");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");

            // aqui é o jeito mais simples
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    if (quantidade == nomes.Length)
                    {
                        Console.WriteLine("Agenda cheia!");
                    }
                    else
                    {
                        Console.Write("Nome: ");
                        nomes[quantidade] = Console.ReadLine();
                        Console.Write("Telefone: ");
                        telefones[quantidade] = Console.ReadLine();
                        quantidade++;
                        Console.WriteLine("Contato adicionado!");
                    }
                    break;

                case 2:
                    if (quantidade == 0)
                    {
                        Console.WriteLine("Agenda vazia!");
                    }
                    else
                    {
                        Console.Write("Digite o nome do contato a remover: ");
                        string nomeRemover = Console.ReadLine();
                        bool encontrado = false;

                        for (int i = 0; i < quantidade; i++)
                        {
                            if (nomes[i] == nomeRemover)
                            {
                                for (int j = i; j < quantidade - 1; j++)
                                {
                                    nomes[j] = nomes[j + 1];
                                    telefones[j] = telefones[j + 1];
                                }
                                quantidade--;
                                encontrado = true;
                                Console.WriteLine("Contato removido!");
                                break;
                            }
                        }

                        if (!encontrado)
                            Console.WriteLine("Contato não encontrado.");
                    }
                    break;

                case 3:
                    if (quantidade == 0)
                    {
                        Console.WriteLine("Agenda vazia!");
                    }
                    else
                    {
                        Console.WriteLine("\n--- Lista de Contatos ---");
                        for (int i = 0; i < quantidade; i++)
                        {
                            Console.WriteLine($"{nomes[i]} - {telefones[i]}");
                        }
                    }
                    break;

                case 4:
                    Console.WriteLine("Saindo...");
                    break;
            }
        } while (opcao != 4);
    }
}