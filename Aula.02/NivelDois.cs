using System;
using System.Net.Http.Headers;

namespace aula02
{
    internal class NivelDois
    {
        private static ConsoleKeyInfo Exibir()
        {
            Console.Clear();
            Console.WriteLine("### Atividade Nivel II ###");
            Console.WriteLine("");
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Soma Dos números ");
            Console.WriteLine("2. Soma e Media ");
            Console.WriteLine("");
            Console.Write("Opção: ");

            return Console.ReadKey(intercept: true);
        }

        public static void Iniciar()
        {
            ConsoleKeyInfo tecla;

            do
            {
                tecla = Exibir();

                switch (tecla.KeyChar)
                {
                    case '0':
                        break;

                    case '1':
                        SomaDosnúmeros();
                        break;

                    case '2':
                        SomaMedia();
                        break;

                }

            } while (tecla.KeyChar != '0');
        }

        private static void SomaDosnúmeros()
        {
            Console.Clear();
            Console.WriteLine("### Contagem Crescente ###\n");

            int limite;
            int soma = 0;

            Console.Write("Qual número deseja contar: ");

            while (!int.TryParse(Console.ReadLine(), out limite) || limite < 1)
            {
                Console.Write("Número inválido! Digite um número inteiro maior ou igual a 1: ");
            }

            Console.WriteLine($"\nContando de 1 até {limite}:");

            for (int i = 1; i <= limite; i++)
            {
                Console.Write(i);
                soma += i;

                if (i < limite)
                {
                    Console.Write(" + ");
                }
            }
            Console.WriteLine($"\nResultado da soma: {soma}");
            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }

        private static void SomaMedia()
        {
            Console.Clear();
            Console.WriteLine("### Soma e Media ###");

            int limite;
            int soma = 0;

            Console.Write("Qual número deseja somar e ver a media: ");

            while (!int.TryParse(Console.ReadLine(), out limite) || limite < 1)
            {
                Console.Write("Número inválido! Digite um número inteiro maior ou igual a 1: ");
            }

            Console.WriteLine($"\nContando de 1 até {limite}:");

            for (int i = 1; i <= limite; i++)
            {
                Console.Write(i);
                soma += i;

                if (i < limite)
                {
                    Console.Write(" + ");
                }
            }

            double media = (double)soma / limite;

            Console.WriteLine($" = {soma}");
            Console.WriteLine($"Media aritmetica: {media:F2}");

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
    }
}