namespace aula02
{
    internal class NivelQuatro
    {
        #region Menu

        private static ConsoleKeyInfo Exibir()
        {
            Console.Clear();
            Console.WriteLine("### Atividade Nivel IV ###");
            Console.WriteLine("");
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Registro de Produtos");
            Console.WriteLine("2. Controle Financeiro");
            Console.WriteLine("3. Controle de Estoque");
            Console.WriteLine("4. Pesquisa de Satisfação");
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
                        RegistroProdutos();
                        break;

                    case '2':
                        ControleFinanceiro();
                        break;

                    case '3':
                        ControleEstoque();
                        break;

                    case '4':
                        PesquisaSatisfacao();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        #endregion

        #region Registro de Produtos

        private static void RegistroProdutos()
        {
            Console.Clear();
            Console.WriteLine("### Registro de Produtos ###\n");

            string descricao;
            string continuar = "s";

            double valorUnitario;
            double subtotal;
            double totalVenda = 0;

            int quantidade;
            int quantidadeItens = 0;
            int totalUnidades = 0;

            while (continuar == "s")
            {
                Console.Write("\nDescrição do produto: ");
                descricao = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(descricao))
                {
                    Console.Write("Descrição inválida! Informe o produto: ");
                    descricao = Console.ReadLine();
                }

                Console.Write("Valor unitário: R$ ");

                while (!double.TryParse(Console.ReadLine(), out valorUnitario) || valorUnitario < 0)
                {
                    Console.Write("Valor inválido! Digite um valor positivo: R$ ");
                }

                Console.Write("Quantidade adquirida: ");

                while (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade <= 0)
                {
                    Console.Write("Quantidade inválida! Digite um número maior que zero: ");
                }

                subtotal = valorUnitario * quantidade;
                totalVenda += subtotal;

                quantidadeItens++;
                totalUnidades += quantidade;

                Console.WriteLine("\n### Produto Registrado ###");
                Console.WriteLine($"Produto: {descricao}");
                Console.WriteLine($"Subtotal: R$ {subtotal:F2}");

                Console.Write("\nDeseja registrar outro produto? (s/n): ");
                continuar = Console.ReadLine().ToLower();

                while (continuar != "s" && continuar != "n")
                {
                    Console.Write("Resposta inválida! Digite s ou n: ");
                    continuar = Console.ReadLine().ToLower();
                }
            }

            Console.WriteLine("\n### Resumo da Venda ###");
            Console.WriteLine($"Quantidade de itens cadastrados: {quantidadeItens}");
            Console.WriteLine($"Quantidade total de unidades: {totalUnidades}");
            Console.WriteLine($"Valor total da venda: R$ {totalVenda:F2}");

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion

        #region Controle Financeiro

        private static void ControleFinanceiro()
        {
            Console.Clear();
            Console.WriteLine("### Controle Financeiro ###\n");

            double saldoInicial;
            double valor;
            double totalReceitas = 0;
            double totalDespesas = 0;
            double saldoFinal;

            int movimentacoes = 0;

            string tipo;
            string continuar = "s";

            Console.Write("Informe o saldo inicial: R$ ");

            while (!double.TryParse(Console.ReadLine(), out saldoInicial))
            {
                Console.Write("Valor inválido! Informe o saldo inicial: R$ ");
            }

            while (continuar == "s")
            {
                Console.Write("\nTipo de movimentação (receita/despesa): ");
                tipo = Console.ReadLine().ToLower();

                while (tipo != "receita" && tipo != "despesa")
                {
                    Console.Write("Tipo inválido! Digite receita ou despesa: ");
                    tipo = Console.ReadLine().ToLower();
                }

                Console.Write("Informe o valor: R$ ");

                while (!double.TryParse(Console.ReadLine(), out valor) || valor <= 0)
                {
                    Console.Write("Valor inválido! Digite um valor maior que zero: R$ ");
                }

                if (tipo == "receita")
                {
                    totalReceitas += valor;
                }
                else
                {
                    totalDespesas += valor;
                }

                movimentacoes++;

                Console.Write("\nDeseja registrar outra movimentação? (s/n): ");
                continuar = Console.ReadLine().ToLower();

                while (continuar != "s" && continuar != "n")
                {
                    Console.Write("Resposta inválida! Digite s ou n: ");
                    continuar = Console.ReadLine().ToLower();
                }
            }

            saldoFinal = saldoInicial + totalReceitas - totalDespesas;

            Console.WriteLine("\n### Resumo Financeiro ###");
            Console.WriteLine($"Saldo inicial: R$ {saldoInicial:F2}");
            Console.WriteLine($"Total de receitas: R$ {totalReceitas:F2}");
            Console.WriteLine($"Total de despesas: R$ {totalDespesas:F2}");
            Console.WriteLine($"Quantidade de movimentações: {movimentacoes}");
            Console.WriteLine($"Saldo final: R$ {saldoFinal:F2}");

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion

        #region Controle de Estoque

        private static void ControleEstoque()
        {
            Console.Clear();
            Console.WriteLine("### Controle de Estoque ###\n");

            string descricao;
            string tipo;
            string continuar = "s";

            int estoqueInicial;
            int quantidade;
            int estoqueAtual;

            Console.Write("Descrição do produto: ");
            descricao = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(descricao))
            {
                Console.Write("Descrição inválida! Informe o produto: ");
                descricao = Console.ReadLine();
            }

            Console.Write("Quantidade inicial em estoque: ");

            while (!int.TryParse(Console.ReadLine(), out estoqueInicial) || estoqueInicial < 0)
            {
                Console.Write("Quantidade inválida! Digite zero ou um número positivo: ");
            }

            estoqueAtual = estoqueInicial;

            while (continuar == "s")
            {
                Console.WriteLine($"\nProduto: {descricao}");
                Console.WriteLine($"Estoque atual: {estoqueAtual}");

                Console.Write("\nTipo de movimentação (entrada/saida): ");
                tipo = Console.ReadLine().ToLower();

                while (tipo != "entrada" && tipo != "saida")
                {
                    Console.Write("Tipo inválido! Digite entrada ou saida: ");
                    tipo = Console.ReadLine().ToLower();
                }

                Console.Write("Informe a quantidade: ");

                while (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade <= 0)
                {
                    Console.Write("Quantidade inválida! Digite um número maior que zero: ");
                }

                if (tipo == "entrada")
                {
                    estoqueAtual += quantidade;
                    Console.WriteLine("Entrada registrada com sucesso!");
                }
                else
                {
                    if (quantidade > estoqueAtual)
                    {
                        Console.WriteLine("Estoque insuficiente! Não é possível realizar essa saída.");
                    }
                    else
                    {
                        estoqueAtual -= quantidade;
                        Console.WriteLine("Saída registrada com sucesso!");
                    }
                }

                Console.Write("\nDeseja registrar outra movimentação? (s/n): ");
                continuar = Console.ReadLine().ToLower();

                while (continuar != "s" && continuar != "n")
                {
                    Console.Write("Resposta inválida! Digite s ou n: ");
                    continuar = Console.ReadLine().ToLower();
                }
            }

            Console.WriteLine("\n### Resumo do Estoque ###");
            Console.WriteLine($"Produto: {descricao}");
            Console.WriteLine($"Estoque inicial: {estoqueInicial}");
            Console.WriteLine($"Saldo final: {estoqueAtual}");

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion

        #region Pesquisa de Satisfação

        private static void PesquisaSatisfacao()
        {
            Console.Clear();
            Console.WriteLine("### Pesquisa de Satisfação ###\n");

            int nota;
            int quantidade = 0;
            int soma = 0;

            int nota1 = 0;
            int nota2 = 0;
            int nota3 = 0;
            int nota4 = 0;
            int nota5 = 0;

            int positivas;

            double media;
            double percentual;

            string continuar = "s";

            while (continuar == "s")
            {
                Console.Write("Informe uma nota de 1 a 5: ");

                while (!int.TryParse(Console.ReadLine(), out nota) || nota < 1 || nota > 5)
                {
                    Console.Write("Nota inválida! Digite um valor entre 1 e 5: ");
                }

                soma += nota;
                quantidade++;

                switch (nota)
                {
                    case 1:
                        nota1++;
                        break;

                    case 2:
                        nota2++;
                        break;

                    case 3:
                        nota3++;
                        break;

                    case 4:
                        nota4++;
                        break;

                    case 5:
                        nota5++;
                        break;
                }

                Console.Write("\nDeseja registrar outra avaliação? (s/n): ");
                continuar = Console.ReadLine().ToLower();

                while (continuar != "s" && continuar != "n")
                {
                    Console.Write("Resposta inválida! Digite s ou n: ");
                    continuar = Console.ReadLine().ToLower();
                }
            }

            Console.WriteLine("\n### Resultado da Pesquisa ###");
            Console.WriteLine($"Quantidade de avaliações: {quantidade}");

            if (quantidade > 0)
            {
                media = (double)soma / quantidade;

                positivas = nota4 + nota5;
                percentual = (double)positivas / quantidade * 100;

                Console.WriteLine($"Média geral: {media:F2}");

                Console.WriteLine("\n### Avaliações por Nota ###");
                Console.WriteLine($"Nota 1: {nota1}");
                Console.WriteLine($"Nota 2: {nota2}");
                Console.WriteLine($"Nota 3: {nota3}");
                Console.WriteLine($"Nota 4: {nota4}");
                Console.WriteLine($"Nota 5: {nota5}");

                Console.WriteLine($"\nPercentual de notas 4 ou 5: {percentual:F2}%");
            }
            else
            {
                Console.WriteLine("Nenhuma avaliação foi registrada.");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        #endregion
    }
}
