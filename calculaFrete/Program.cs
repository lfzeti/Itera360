using System;

class Program
{
    static void Main()
    {
        string nomeCliente, nomeProduto;
        int nomeRegiao;

        Console.WriteLine("Bem-vindo ao Calculador de Frete!" );
        Console.WriteLine("Por favor, insira seu nome: ");
        nomeCliente = Console.ReadLine();

        Console.WriteLine("Olá, " + nomeCliente + "! Qual produto você deseja comprar?");
        nomeProduto = Console.ReadLine();

        Console.WriteLine("Escolha uma das regiões a seguir para calcular o frete:");
        Console.WriteLine("1 - Norte");
        Console.WriteLine("2 - Nordeste");
        Console.WriteLine("3 - Sul");
        Console.WriteLine("4 - Sudeste");
        Console.WriteLine("5 - Centro-Oeste");
        nomeRegiao = Convert.ToInt32(Console.ReadLine());
        
        calcularFrete(nomeRegiao, nomeCliente, nomeProduto);

        static void calcularFrete(int nomeRegiao, string nomeCliente, string nomeProduto)
        {
            double valorFrete;
            
            if (nomeRegiao == 1)
            {
                valorFrete = 40.00;
                Console.WriteLine("Olá, " + nomeCliente + ". O valor do frete para enviar o " + nomeProduto + " para a região Norte é R$" + valorFrete);
            }
            else if (nomeRegiao == 2)
            {
                valorFrete = 30.00;
                Console.WriteLine("Olá, " + nomeCliente + ". O valor do frete para enviar o " + nomeProduto + " para a região Nordeste é R$" + valorFrete);
            }
            else if (nomeRegiao == 3)
            {
                valorFrete = 20.00;
                Console.WriteLine("Olá, " + nomeCliente + ". O valor do frete para enviar o " + nomeProduto + " para a região Sul é R$" + valorFrete);
            }
            else if (nomeRegiao == 4)
            {
                valorFrete = 20.00;
                Console.WriteLine("Olá, " + nomeCliente + ". O valor do frete para enviar o " + nomeProduto + " para a região Sudeste é R$" + valorFrete);
            }
            else if (nomeRegiao == 5)
            {
                valorFrete = 25.00;
                Console.WriteLine("Olá, " + nomeCliente + ". O valor do frete para enviar o " + nomeProduto + " para a região Centro-Oeste é R$" + valorFrete);
            }
            else
            {
                Console.WriteLine("Região inválida.");
            }
        }
        
    }
}