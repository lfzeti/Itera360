using System;

class Program
{
    static void Main()
    {
        string nomeCliente, cidadeCliente;

        Console.WriteLine("Bem-vindo à Fábrica!" );
        Console.WriteLine("Por favor, insira seu nome: ");
        nomeCliente = Console.ReadLine();

        Console.WriteLine("Olá, " + nomeCliente + "! De qual cidade você é?");
        cidadeCliente = Console.ReadLine();

        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine("Processando seu pedido... " + (i) + "% concluído.");

            if (i == 25)
            {
                Console.WriteLine("Estamos a 25% do seu pedido! Aproveite um café enquanto espera em " + cidadeCliente);
            }

            else if (i == 50)
            {
                Console.WriteLine("Estamos a 50% do seu pedido! Aproveite a vista maravilhosa de " + cidadeCliente + " enquanto espera!");
            }
            else if (i == 75)
            {
                Console.WriteLine("Estamos a 75% do seu pedido! Que tal um lanche enquanto espera em" + cidadeCliente + "?");
            }
            else if (i == 90)
            {
                Console.WriteLine("Estamos a 90% do seu pedido! Estamos quase lá!");
            }
            else if (i == 100)
            {
                Console.WriteLine("Seu pedido está pronto! Obrigado por escolher nossa fábrica, " + nomeCliente + " de " + cidadeCliente + "!");
            }
            
        }
    }
}