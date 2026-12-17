using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ControleDeGastos;

Console.WriteLine($"=== SEJA BEM VINDO AO SEU 'CONTROLE DE GASTOS' ===");
Console.WriteLine($"Pressione Enter para continuar...");
Console.ReadLine();

Carteira carteira = new Carteira();

var categorias = new List<string> { "Salário", "Alimentação", "Transporte", "Moradia", "Lazer", "Outros" };

string entrada;
do
{
    Console.Clear();
    Console.WriteLine($"=== CONTROLE DE GASTOS ===");
    Console.WriteLine($"1 - Novo lançamento | 2 - Listar | 3 - Saldo | 4 - Por categoria\n5 - Editar | 6 - Remover | 0 - Sair");
    entrada = Console.ReadLine();

    if (Menu.TryParse(entrada, out Menu numero))
    {
        Console.WriteLine($"Escolha: {numero}");

        switch (numero)
        {
            case Menu.NovoLancamento:

                DateTime dataEscolhida = DateTime.Today;
                string descricaoEscolhida = "";
                string tipoEscolhido = "";
                string categEscolhida = "";
                double valorEscolhido = 0.0;
                bool sair = false;

                // Pedindo a data do Lançamento
                do
                {
                    Console.Clear();
                    Console.Write($"Qual a data do Lançamento? (dd/MM/yyyy)");
                    if (DateTime.TryParse(Console.ReadLine(), out DateTime data))
                    {
                        Console.WriteLine(data.ToString("dd/MM/yyyy"));
                        dataEscolhida = data;
                        Console.WriteLine($"Pressione Enter...");
                        Console.ReadLine();
                        sair = true;
                    }
                    else
                    {
                        Console.WriteLine($"Data inválida.");
                        Console.WriteLine($"Pressione Enter...");
                        Console.ReadLine();
                    }
                } while (sair == false);


                // Pedindo a descrição do Lançamento
                sair = false;
                do
                {
                    Console.Clear();
                    Console.Write($"Descrição do valor: ");
                    string descricao = Console.ReadLine();
                    if (descricao == "")
                    {
                        Console.WriteLine($"Digite uma descrição.");
                        Console.WriteLine($"Pressione Enter...");
                        Console.ReadLine();
                    }
                    else
                    {
                        descricaoEscolhida = descricao;
                        sair = true;
                    }
                } while (sair == false);


                // Pedindo o tipo de Lançamento
                sair = false;
                do
                {
                    Console.Clear();
                    Console.WriteLine($"Qual o tipo? ");
                    Console.Write($"1 - Receita | 2 -Despesa   ");
                    if (int.TryParse(Console.ReadLine(), out int tipo))
                    {
                        if (tipo == 1)
                        {
                            tipoEscolhido = "receita";
                            sair = true;
                        }
                        else if (tipo == 2)
                        {
                            tipoEscolhido = "despesa";
                            sair = true;
                        }
                        else
                        {
                            Console.WriteLine($"Você digitou um valor inválido.");
                            Console.WriteLine($"Pressione Enter...");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Opção inválida");
                        Console.WriteLine($"Pressione Enter...");
                        Console.ReadLine();
                    }
                } while (sair == false);


                // Pedindo a categoria do Lançamento
                sair = false;
                do
                {
                    Console.Clear();
                    Console.WriteLine($"Escolha uma das categorias: ");
                    int pos = 1;
                    foreach (string c in categorias)
                    {
                        Console.Write($"{pos}. {categorias[pos - 1]} | ");
                        pos++;
                    }
                    if (int.TryParse(Console.ReadLine(), out int n))
                    {
                        if (n >= 1 && n <= categorias.Count())
                        {
                            categEscolhida = categorias[n - 1];
                            sair = true;
                        }
                        else
                        {
                            Console.WriteLine($"Valor inválido.");
                            Console.WriteLine($"Pressione Enter...");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Opção inválida.");
                        Console.WriteLine($"Pressione Enter...");
                        Console.ReadLine();
                    }
                } while (sair == false);


                // Pedindo o valor do Lançamento
                sair = false;
                do
                {
                    Console.Clear();
                    Console.WriteLine($"Qual o valor do lançamento? ");

                    if (double.TryParse(Console.ReadLine(), out double valor))
                    {
                        if (valor <= 0.0)
                        {
                            Console.WriteLine($"Não é aceito valores negativos ou nulos");
                            Console.WriteLine($"Pressione Enter...");
                            Console.ReadLine();
                        }
                        else
                        {
                            valorEscolhido = valor;
                            sair = true;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Digite um valor positivo com duas casas decimais.");
                        Console.WriteLine($"Pressione Enter...");
                        Console.ReadLine();
                    }
                } while (sair == false);

                Lancamento lancamento = new Lancamento(dataEscolhida, descricaoEscolhida, tipoEscolhido, categEscolhida, valorEscolhido);
                break;

            case Menu.Listar:

                break;

            case Menu.Saldo:

                break;

            case Menu.PorCategoria:

                break;

            case Menu.Editar:

                break;

            case Menu.Remover:

                break;

            case Menu.Sair:

                break;

            default:
                Console.WriteLine($"Opção inválida! Digite um dos valores listados.");
                Console.WriteLine($"Pressione Enter...");
                Console.ReadLine();
                break;
        }
    }
    else
    {
        Console.WriteLine($"Entrada inválida!");
        Console.WriteLine($"Pressione Enter...");
        Console.ReadLine();
    }
} while (entrada != "0");
