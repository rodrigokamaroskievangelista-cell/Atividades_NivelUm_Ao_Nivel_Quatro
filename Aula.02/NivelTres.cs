using System;

namespace aula02
{
    internal class NivelTres
    {
        private static ConsoleKeyInfo Exibir()
        {
            Console.Clear();
            Console.WriteLine("### Atividade Nivel III ###");
            Console.WriteLine("");
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Validação de Idade");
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
                        ValidacaoIdade();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        private static void ValidacaoIdade()
        {
            Console.Clear();
            Console.WriteLine("### Validação de Idade ###\n");

            int idade;

            Console.Write("Informe sua idade: ");

            while (!int.TryParse(Console.ReadLine(), out idade) || idade < 0 || idade > 120)
            {
                Console.Write("Idade inválida! Digite uma idade entre 0 e 120: ");
            }

            Console.WriteLine($"\nIdade informada: {idade} anos");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}