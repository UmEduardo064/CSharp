using System; 
namespace TourOfCsharp;
class Program
{
    static void Main()
    {
        string nome, idade;

        Console.Write("NOME:");
        nome = Console.ReadLine();
        
        Console.WriteLine();

        Console.Write("IDADE:");
        idade = Console.ReadLine();

        Console.Write($"Ola, {nome}! Voce tem {idade} anos!");
    }    
}