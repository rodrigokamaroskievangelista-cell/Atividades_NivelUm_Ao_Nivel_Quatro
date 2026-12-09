using System;

namespace aula02
{
    internal class NivelUm
    {
        private static ConsoleKeyInfo Exibir()
        {
            Console.Clear();
            Console.WriteLine("### Atividade Nivel I ###");
            Console.WriteLine("");
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Contagem Crescente");
            Console.WriteLine("2. Contagem Regressiva");
            Console.WriteLine("3. Números pares");
            Console.WriteLine("4. Números Ímpares ");
            Console.WriteLine("5. Invervalo de Números");
            Console.WriteLine("6. Tabuada");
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
                        ContagemCrescente();
                        break;

                    case '2':
                        ContagemRegressiva();
                        break;

                    case '3':
                        ContagemPares();
                        break;
                    
                    case '4':
                        ContagemImpares();
                        break;

                    case '5':
                        IntervaloPerso();
                        break;

                    case '6':
                        Tabuada();
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida!");
                        Console.ReadKey(intercept: true);
                        break;
                }
            } while (tecla.KeyChar != '0');
        }

        #region Crescente
        private static void ContagemCrescente()
        {
            Console.Clear();
            Console.WriteLine("### Contagem Crescente ###\n");

            int limite;
            Console.Write("Qual número deseja contar: ");

            while (!int.TryParse(Console.ReadLine(), out limite) || limite < 1)
            {
                Console.Write("Número inválido! Digite um número inteiro maior ou igual a 1: ");
            }

            Console.WriteLine($"\nContando de 1 até {limite}:");

            for (int i = 1; i <= limite; i++)
            {
                Console.Write($"{i} ");
            }

            Console.WriteLine("\n\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Regressiva
        private static void ContagemRegressiva()
        {
            Console.Clear();
            Console.WriteLine("### Contagem Regressiva ###\n");

            int limite;
            Console.Write("Qual número deseja recontar: ");

            while (!int.TryParse(Console.ReadLine(), out limite) || limite < 1)
            {
                Console.Write("Número inválido! Digite um número inteiro maior ou igual a 1: ");
            }

            Console.WriteLine($"\nContando de {limite} até 1:");

            for (int i = limite; i >= 1; i--)
            {
                Console.Write($"{i} ");
            }

            Console.WriteLine("\n\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Pares
        private static void ContagemPares()
        {
            Console.Clear();
            Console.WriteLine("### Contagem de Números Pares ###\n");

            int limite;
            Console.Write("Até qual número deseja contar e ver quais são pares: ");

            while (!int.TryParse(Console.ReadLine(), out limite) || limite < 1)
            {
                Console.Write("Número inválido! Digite um número inteiro maior ou igual a 1: ");
            }

            Console.WriteLine($"\nContando de 1 até {limite} é exibir pares:");

            for (int i = 1; i <= limite; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write($"{i} ");
                }
            }

            Console.WriteLine("\n\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        #region Ímpares
        private static void ContagemImpares()
        {
            Console.Clear();
            Console.WriteLine("### Contagem de Números Ímpares ###\n");

            int limite;
            Console.Write("Até qual número deseja contar e ver quais são ímpares: ");

            while (!int.TryParse(Console.ReadLine(), out limite) || limite < 1)
            {
                Console.Write("Número inválido! Digite um número inteiro maior ou igual a 1: ");
            }

            Console.WriteLine($"\nContando de 1 até {limite} é exibir Ìmpares: ");

            for (int i = 1; i <= limite; i++)
            {
                if (i % 2 != 0)
                {
                    Console.Write($"{i}, ");
                }
            }

            Console.WriteLine("\n\nPressione qualquer tecla para voltar...");
            Console.ReadKey(intercept: true);
        }
        #endregion

        private static void IntervaloPerso()
        {
            Console.Clear();
            Console.WriteLine("### Intervalo personalizado ### \n");

            int inicial, final;
            Console.Write("Informe um valor inicial: ");
            inicial = int.Parse(Console.ReadLine());

            Console.Write("Informe um valor final:  ");
            final = int.Parse(Console.ReadLine());

            Console.WriteLine("\nNúmero invalido: ");

            for(int i = inicial; i <= final; i++)
            {
                Console.WriteLine(i);
            }
            Console.ReadKey();
        }

        private static void Tabuada()
        {
            Console.Clear();
            Console.WriteLine("## Tabuada ##");

            int numero;

            Console.Write("Informe um Nuúmero da Tabuada: ");
            numero = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{numero} x {i} = {numero * i} ");
            }
            
            Console.ReadKey();
        }
    }
}
