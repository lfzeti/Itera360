using System;

class Program
{
    static void Main()
    {
        int idadeEquipamento;
        string nomeEquipamento;

        Console.WriteLine("Bem-vindo ao Serviço de Manutenção de Equipamentos!" );
        Console.WriteLine("Por favor, insira o nome do equipamento: ");
        nomeEquipamento = Console.ReadLine();

        Console.WriteLine("Qual é a idade do equipamento em anos?");
        idadeEquipamento = int.Parse(Console.ReadLine());

        calcularVidaUtil(idadeEquipamento, nomeEquipamento);

        static void calcularVidaUtil(int idadeEquipamento, string nomeEquipamento = "")
        {
            if (idadeEquipamento == 1)
            {
                Console.WriteLine("A vida útil do " + nomeEquipamento + " em anos de uso intensivo é de 3 anos.");
            }
            else if (idadeEquipamento == 2)
            {
                Console.WriteLine("A vida útil do " + nomeEquipamento + " em anos de uso intensivo é de 2 anos.");
            }
            else if (idadeEquipamento >= 3)
            {
                Console.WriteLine("A vida útil do " + nomeEquipamento + " em anos de uso intensivo é de 1 ano.");
            }           
            else
            {
                Console.WriteLine("Idade do equipamento inválida.");
            }
        }

    }
}