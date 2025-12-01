using System;

class Program
{
    static void Main()
    {
        string nomeUsuario, tituloLivro;
        
        Console.WriteLine("Bem-vindo à Biblioteca!" );
        Console.WriteLine("Por favor, insira seu nome: ");
        nomeUsuario = Console.ReadLine();

        Console.WriteLine("Olá, " + nomeUsuario + "! Qual livro você gostaria de pegar emprestado?");
        tituloLivro = Console.ReadLine();

        Console.WriteLine("Obrigado, " + nomeUsuario + ". O livro " + tituloLivro + " foi reservado com sucesso!");
    }
}