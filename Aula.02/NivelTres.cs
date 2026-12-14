
using System;

namespace aula02
{
    internal class NivelTres
    {
        #region Menu

        private static ConsoleKeyInfo Exibir()
        {
            Console.Clear();
            Console.WriteLine("### Atividade Nivel III ###");
            Console.WriteLine("");
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Validação de Idade");
            Console.WriteLine("2. Validação de Notas");
            Console.WriteLine("3. Somando até digitar zero");
            Console.WriteLine("4. Controle de Acesso");
            Console.WriteLine("5. Jogo de Adivinhação");
            Console.WriteLine("6. Calculadora Contínua");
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

                    case '4':
                        ControleAcesso();
                        break;

                    case '5':
                        JogoAdivinhacao();
                        break;

                    case '6':
                        CalculadoraContinua();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        #endregion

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

        #region Controle de Acesso

        private static void ControleAcesso()
        {
            Console.Clear();
            Console.WriteLine("### Controle de Acesso ###");

            string senhaCorreta = "1234";
            string senhaDigitada;
            int tentativas = 0;

            while (tentativas < 3)
            {
                Console.Write("\nDigite a senha: ");
                senhaDigitada = Console.ReadLine();

                if (senhaDigitada == senhaCorreta)
                {
                    Console.WriteLine("\nAcesso permitido!");
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    return;
                }
                else
                {
                    tentativas++;
                    Console.WriteLine("Senha incorreta! Tentativas restantes: " + (3 - tentativas));
                }
            }

            Console.WriteLine("\nAcesso bloqueado!");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion

        #region Jogo de Adivinhação

        private static void JogoAdivinhacao()
        {
            Console.Clear();
            Console.WriteLine("### Jogo de Adivinhação ###\n");

            Random random = new Random();
            int numeroSecreto = random.Next(1, 101);
            int numero;
            int tentativas = 0;

            while (true)
            {
                Console.Write("Tente adivinhar o número (1 a 100): ");

                if (!int.TryParse(Console.ReadLine(), out numero) || numero < 1 || numero > 100)
                {
                    Console.WriteLine("Valor inválido! Digite um número entre 1 e 100.");
                    continue;
                }

                tentativas++;

                if (numero == numeroSecreto)
                {
                    Console.WriteLine("\nParabéns! Você acertou!");
                    Console.WriteLine($"Número secreto: {numeroSecreto}");
                    Console.WriteLine($"Tentativas realizadas: {tentativas}");
                    break;
                }
                else if (numero > numeroSecreto)
                {
                    Console.WriteLine("O número secreto é menor!");
                }
                else
                {
                    Console.WriteLine("O número secreto é maior!");
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion

        #region Calculadora Contínua

        private static void CalculadoraContinua()
        {
            Console.Clear();
            Console.WriteLine("### Calculadora Contínua ###");

            double numero1;
            double numero2;
            double resultado;
            char operacao;
            string continuar = "s";

            while (continuar == "s")
            {
                Console.Write("\nInforme o primeiro número: ");

                while (!double.TryParse(Console.ReadLine(), out numero1))
                {
                    Console.Write("Valor inválido! Digite um número: ");
                }

                Console.Write("Informe a operação (+, -, *, /): ");
                operacao = Console.ReadKey().KeyChar;

                Console.WriteLine();

                while (operacao != '+' && operacao != '-' && operacao != '*' && operacao != '/')
                {
                    Console.Write("Operação inválida! Digite (+, -, *, /): ");
                    operacao = Console.ReadKey().KeyChar;
                    Console.WriteLine();
                }

                Console.Write("Informe o segundo número: ");

                while (!double.TryParse(Console.ReadLine(), out numero2))
                {
                    Console.Write("Valor inválido! Digite um número: ");
                }

                switch (operacao)
                {
                    case '+':
                        resultado = numero1 + numero2;
                        Console.WriteLine($"Resultado: {resultado}");
                        break;

                    case '-':
                        resultado = numero1 - numero2;
                        Console.WriteLine($"Resultado: {resultado}");
                        break;

                    case '*':
                        resultado = numero1 * numero2;
                        Console.WriteLine($"Resultado: {resultado}");
                        break;

                    case '/':
                        if (numero2 == 0)
                        {
                            Console.WriteLine("Erro! Não é possível dividir por zero.");
                        }
                        else
                        {
                            resultado = numero1 / numero2;
                            Console.WriteLine($"Resultado: {resultado}");
                        }
                        break;
                }

                Console.Write("\nDeseja realizar outro cálculo? (s/n): ");
                continuar = Console.ReadLine().ToLower();

                while (continuar != "s" && continuar != "n")
                {
                    Console.Write("Resposta inválida! Digite s ou n: ");
                    continuar = Console.ReadLine().ToLower();
                }
            }

            Console.WriteLine("\nCalculadora encerrada!");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion
    }
}
