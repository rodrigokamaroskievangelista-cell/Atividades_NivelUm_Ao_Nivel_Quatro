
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
            Console.WriteLine("2. Validação de Notas");
            Console.WriteLine("3. Somando até digitar zero");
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

                    case '2':
                        ValidacaoNotas();
                        break;

                    case '3':
                        SomandoAteZero();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        #region Validação de Idade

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

        #endregion

        #region Validação de Notas

        private static void ValidacaoNotas()
        {
            Console.Clear();
            Console.WriteLine("### Validação de Notas ###");

            double nota1;
            double nota2;

            Console.Write("Informe a primeira nota: ");

            while (!double.TryParse(Console.ReadLine(), out nota1) || nota1 < 0 || nota1 > 10)
            {
                Console.Write("Nota inválida! Digite um valor entre 0 e 10: ");
            }

            Console.Write("\nInforme a segunda nota: ");

            while (!double.TryParse(Console.ReadLine(), out nota2) || nota2 < 0 || nota2 > 10)
            {
                Console.Write("Nota inválida! Digite um valor entre 0 e 10: ");
            }

            double media = (nota1 + nota2) / 2;

            Console.WriteLine("\n### Resultado ###");
            Console.WriteLine($"Primeira nota: {nota1}");
            Console.WriteLine($"Segunda nota: {nota2}");
            Console.WriteLine($"Média: {media:F2}");

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion

        #region Somando até digitar zero

        private static void SomandoAteZero()
        {
            Console.Clear();
            Console.WriteLine("### Somando Até Digitar Zero ###\n");

            int numero;
            int quantidade = 0;
            int soma = 0;

            Console.Write("Digite um número inteiro (0 para encerrar): ");

            while (true)
            {
                if (!int.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Valor inválido! Digite um número inteiro: ");
                    continue;
                }

                if (numero == 0)
                {
                    break;
                }

                soma += numero;
                quantidade++;

                Console.Write("Digite outro número inteiro (0 para encerrar): ");
            }

            Console.WriteLine("\n### Resultado ###");
            Console.WriteLine($"Quantidade de números: {quantidade}");
            Console.WriteLine($"Soma: {soma}");

            if (quantidade > 0)
            {
                double media = (double)soma / quantidade;
                Console.WriteLine($"Média: {media:F2}");
            }
            else
            {
                Console.WriteLine("Nenhum número informado. Não foi possível calcular a média.");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion
    }
}
