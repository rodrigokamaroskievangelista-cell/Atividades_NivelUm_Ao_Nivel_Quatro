
using System;

namespace aula02
{
    internal class NivelDois
    {
        #region Menu
        private static ConsoleKeyInfo Exibir()
        {
            Console.Clear();
            Console.WriteLine("### Atividade Nivel II ###");
            Console.WriteLine("");
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Soma Dos números");
            Console.WriteLine("2. Soma e Media");
            Console.WriteLine("3. Positivos, Negativos e Zeros");
            Console.WriteLine("4. Soma Pares e Ímpares");
            Console.WriteLine("5. Maior e Menor");
            Console.WriteLine("6. Fatorial");
            Console.WriteLine("7. Resultado Escolar");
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

                    case '3':
                        PositivoNegativo();
                        break;

                    case '4':
                        ParImparSoma();
                        break;

                    case '5':
                        MaiorMenor();
                        break;

                    case '6':
                        Fatorial();
                        break;

                    case '7':
                        ResultadoEscolar();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }
        #endregion

        #region Soma de 1 até 100
        private static void SomaDosnúmeros()
        {
            Console.Clear();
            Console.WriteLine("### Soma de 1 até 100 ###\n");

            int soma = 0;

            for (int i = 1; i <= 100; i++)
            {
                Console.Write(i);
                soma += i;

                if (i < 100)
                {
                    Console.Write(" + ");
                }
            }

            Console.WriteLine($"\n\nResultado da soma: {soma}");
            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Soma e Média
        private static void SomaMedia()
        {
            Console.Clear();
            Console.WriteLine("### Soma e Média ###\n");

            int limite;
            double soma = 0;

            Console.Write("Quantos números deseja informar: ");

            while (!int.TryParse(Console.ReadLine(), out limite) || limite < 1)
            {
                Console.Write("Número inválido! Digite uma quantidade maior que zero: ");
            }

            for (int i = 1; i <= limite; i++)
            {
                double numero;

                Console.Write($"Informe o {i}º número: ");

                while (!double.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Número inválido! Digite novamente: ");
                }

                soma += numero;
            }

            double media = soma / limite;

            Console.Clear();
            Console.WriteLine("### Resultado - Soma e Média ###\n");
            Console.WriteLine($"Soma dos números: {soma:F2}");
            Console.WriteLine($"Média aritmética: {media:F2}");

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Positivos, Negativos e Zeros
        private static void PositivoNegativo()
        {
            Console.Clear();
            Console.WriteLine("### Positivos, Negativos e Zeros ###\n");

            int positivo = 0;
            int negativo = 0;
            int zero = 0;

            for (int i = 1; i <= 10; i++)
            {
                int numero;
                Console.Write($"Informe o {i}º número inteiro: ");

                while (!int.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Valor inválido! Digite um número inteiro: ");
                }

                if (numero > 0)
                {
                    positivo++;
                }
                else if (numero < 0)
                {
                    negativo++;
                }
                else
                {
                    zero++;
                }
            }

            Console.Clear();
            Console.WriteLine("### Resultado - Positivos, Negativos e Zeros ###\n");
            Console.WriteLine($"Total de positivos: {positivo}");
            Console.WriteLine($"Total de negativos: {negativo}");
            Console.WriteLine($"Total de zeros:     {zero}");

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Pares e Ímpares
        private static void ParImparSoma()
        {
            Console.Clear();
            Console.WriteLine("### Pares e Ímpares ###\n");

            int qtdPares = 0;
            int somaPares = 0;
            int qtdImpares = 0;
            int somaImpares = 0;

            for (int i = 1; i <= 10; i++)
            {
                int numero;
                Console.Write($"Informe o {i}º número inteiro: ");

                while (!int.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Valor inválido! Digite um número inteiro: ");
                }

                if (numero % 2 == 0)
                {
                    qtdPares++;
                    somaPares += numero;
                }
                else
                {
                    qtdImpares++;
                    somaImpares += numero;
                }
            }

            Console.Clear();
            Console.WriteLine("### Resultado - Pares e Ímpares ###\n");
            Console.WriteLine($"Quantidade de pares:   {qtdPares}");
            Console.WriteLine($"Soma dos pares:        {somaPares}\n");
            Console.WriteLine($"Quantidade de ímpares: {qtdImpares}");
            Console.WriteLine($"Soma dos ímpares:      {somaImpares}");

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Maior e Menor
        private static void MaiorMenor()
        {
            Console.Clear();
            Console.WriteLine("### Maior e Menor Número ###\n");

            int maior = 0;
            int menor = 0;

            for (int i = 1; i <= 10; i++)
            {
                int numero;
                Console.Write($"Informe o {i}º número inteiro: ");

                while (!int.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Valor inválido! Digite um número inteiro: ");
                }

                if (i == 1)
                {
                    maior = numero;
                    menor = numero;
                }
                else
                {
                    maior = Math.Max(maior, numero);
                    menor = Math.Min(menor, numero);
                }
            }

            Console.Clear();
            Console.WriteLine("### Resultado - Maior e Menor Número ###\n");
            Console.WriteLine($"Maior número informado: {maior}");
            Console.WriteLine($"Menor número informado: {menor}");

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Fatorial
        private static void Fatorial()
        {
            Console.Clear();
            Console.WriteLine("### Fatorial ###\n");

            int numero;
            long resultado = 1;

            Console.Write("Digite um número entre 0 e 20: ");

            while (!int.TryParse(Console.ReadLine(), out numero) ||
                   numero < 0 || numero > 20)
            {
                Console.Write("Número inválido! Digite entre 0 e 20: ");
            }

            for (int i = numero; i > 1; i--)
            {
                resultado *= i;
            }

            Console.WriteLine($"\n{numero}! = {resultado}");

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Resultado Escolar
        private static void ResultadoEscolar()
        {
            Console.Clear();
            Console.WriteLine("### Resultado Escolar ###\n");

            int quantidade;
            int aprovados = 0;
            int reprovados = 0;

            double somaMedias = 0;

            Console.Write("Quantidade de alunos: ");

            while (!int.TryParse(Console.ReadLine(), out quantidade) ||
                   quantidade < 1)
            {
                Console.Write("Quantidade inválida! Digite novamente: ");
            }

            for (int i = 1; i <= quantidade; i++)
            {
                Console.Write($"\nNome do aluno {i}: ");
                string nome = Console.ReadLine() ?? "";

                double media;

                Console.Write($"Média final de {nome}: ");

                while (!double.TryParse(Console.ReadLine(), out media) ||
                       media < 0 || media > 10)
                {
                    Console.Write("Média inválida! Digite entre 0 e 10: ");
                }

                somaMedias += media;

                if (media >= 7)
                {
                    aprovados++;
                }
                else
                {
                    reprovados++;
                }
            }

            double mediaGeral = somaMedias / quantidade;
            double percentual = (double)aprovados / quantidade * 100;

            Console.Clear();
            Console.WriteLine("### Resultado da Turma ###\n");
            Console.WriteLine($"Aprovados: {aprovados}");
            Console.WriteLine($"Reprovados: {reprovados}");
            Console.WriteLine($"Média geral: {mediaGeral:F2}");
            Console.WriteLine($"Aprovação: {percentual:F2}%");

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion
    }
}
