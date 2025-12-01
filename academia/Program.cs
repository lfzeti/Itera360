using System;

class Program
{
    static void Main()
    {
        string nomeUsuario;
        int idadeCliente;
        double valorMensalidade;

        Console.WriteLine("Bem-vindo à Academia!" );
        Console.WriteLine("Por favor, insira seu nome: ");
        nomeUsuario = Console.ReadLine();

        Console.WriteLine("Olá, " + nomeUsuario + "! Por favor, insira sua idade: ");
        idadeCliente = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Qual é o valor da mensalidade?");
        valorMensalidade = Convert.ToDouble(Console.ReadLine());


        if (idadeCliente >= 40  && idadeCliente <= 50)
        {
            valorMensalidade = valorMensalidade - (valorMensalidade * 0.1);
        }

        else if (idadeCliente > 50)
        {
            valorMensalidade = valorMensalidade - (valorMensalidade * 0.2);
        }

        else
        {
            valorMensalidade = valorMensalidade;
        }

        Console.WriteLine("Obrigado, " + nomeUsuario + ". Sua mensalidade é: R$" + valorMensalidade);
    }
}
    