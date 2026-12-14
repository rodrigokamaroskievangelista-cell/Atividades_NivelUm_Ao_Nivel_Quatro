using aula02;
using System;

internal class Menu
{
    private static ConsoleKeyInfo Exibir()
    {
        Console.Clear();
        Console.WriteLine("### Atividade Nivel I ao IV ###");
        Console.WriteLine("");
        Console.WriteLine("0. Sair");
        Console.WriteLine("1. Apresentar Nivel I ");
        Console.WriteLine("2. Apresentar Nivel II");
        Console.WriteLine("3. Apresentar Nivel III");
        Console.WriteLine("4. Apresentar NIvel IV");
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
                    Console.WriteLine("\nSaindo do Programa....");
                    break;

                case '1':
                    NivelUm.Iniciar();
                    break;
                
                case '2':
                    NivelDois.Iniciar();
                    break;

                case '3':
                    NivelTres.Iniciar();
                    break;

                case '4':
                    NivelQuatro.Iniciar();
                    break;

                default:
                    Console.WriteLine("\nOpção inválida! Pressione qualquer tecla...");
                    Console.ReadKey(intercept: true);
                    break;
            }
        } while (tecla.KeyChar != '0');
    }
}
