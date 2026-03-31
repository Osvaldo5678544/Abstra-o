using System;

namespace Abstração
{
    internal class Program
    {
        static void Main()
        {
            Entrega entrega = new Entrega();

            Console.Write("Remetente: ");
            entrega.Remetente = Console.ReadLine();

            Console.Write("Peso: ");
            entrega.Peso = double.Parse(Console.ReadLine());

            Console.Write("Distancia: ");
            entrega.Distancia = double.Parse(Console.ReadLine());

            entrega.DataEnvio = DateTime.Now;

            entrega.GerarCodigo();

            Console.WriteLine("Codigo gerado: " + entrega.Codigo);

            Console.WriteLine("Tipo de frete:");
            Console.WriteLine("1 - Eco");
            Console.WriteLine("2 - Normal");
            Console.WriteLine("3 - Expressa");
            Console.WriteLine("4 - Prioritaria");

            int opcao = int.Parse(Console.ReadLine());

            double valor = 0;

            if (opcao == 1)
            {
                ECO f = new ECO();
                valor = f.Calcular(entrega);
            }
            else if (opcao == 2)
            {
                Normal f = new Normal();
                valor = f.Calcular(entrega);
            }
            else if (opcao == 3)
            {
                Expressa f = new Expressa();
                valor = f.Calcular(entrega);
            }
            else if (opcao == 4)
            {
                Prioritaria f = new Prioritaria();
                valor = f.Calcular(entrega);
            }

            Console.WriteLine("Valor do frete: " + valor);

            Console.ReadKey();
        }
    }
}