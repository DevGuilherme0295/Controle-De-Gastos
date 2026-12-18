using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using ControleDeGastos;

// Garante que acentos e as bordas do cabeçalho apareçam certos no terminal
Console.OutputEncoding = Encoding.UTF8;

Console.Clear();
Cabecalho("Bem-vindo ao seu controle de gastos!");
Pausa();

Carteira carteira = new Carteira();

var categorias = new List<string> { "Salário", "Alimentação", "Transporte", "Moradia", "Lazer", "Outros" };

string entrada;
do
{
    Cabecalho("Menu principal");
    Console.WriteLine("  [1] Novo lançamento");
    Console.WriteLine("  [2] Listar lançamentos");
    Console.WriteLine("  [3] Saldo");
    Console.WriteLine("  [4] Gastos por categoria");
    Console.WriteLine("  [5] Editar lançamento");
    Console.WriteLine("  [6] Remover lançamento");
    Console.WriteLine("  [0] Sair");
    Console.WriteLine();
    Console.Write("  Escolha uma opção: ");
    entrada = Console.ReadLine();

    if (Menu.TryParse(entrada, out Menu numero))
    {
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
                    Cabecalho("Novo lançamento");
                    Console.Write("  Data (dd/MM/aaaa) ou Enter para hoje: ");
                    string textoData = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(textoData))
                    {
                        // Enter vazio: fica com a data de hoje (valor inicial da variável)
                        sair = true;
                    }
                    else if (DateTime.TryParse(textoData, out DateTime data))
                    {
                        dataEscolhida = data;
                        sair = true;
                    }
                    else
                    {
                        Erro("Data inválida. Use o formato dd/MM/aaaa, ex.: 14/12/2026.");
                    }
                } while (sair == false);


                // Pedindo a descrição do Lançamento
                sair = false;
                do
                {
                    Cabecalho("Novo lançamento");
                    Console.Write("  Descrição: ");
                    string descricao = Console.ReadLine();
                    if (descricao == "")
                    {
                        Erro("A descrição não pode ficar vazia.");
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
                    Cabecalho("Novo lançamento");
                    Console.WriteLine("  Tipo do lançamento:");
                    Console.WriteLine("  [1] Receita");
                    Console.WriteLine("  [2] Despesa");
                    Console.WriteLine();
                    Console.Write("  Escolha: ");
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
                            Erro("Escolha 1 ou 2.");
                        }
                    }
                    else
                    {
                        Erro("Digite apenas o número da opção.");
                    }
                } while (sair == false);


                // Pedindo a categoria do Lançamento
                sair = false;
                do
                {
                    Cabecalho("Novo lançamento");
                    Console.WriteLine("  Categoria:");
                    int posCat = 1;
                    foreach (string c in categorias)
                    {
                        Console.WriteLine($"  [{posCat}] {categorias[posCat - 1]}");
                        posCat++;
                    }
                    Console.WriteLine();
                    Console.Write("  Escolha: ");
                    if (int.TryParse(Console.ReadLine(), out int n))
                    {
                        if (n >= 1 && n <= categorias.Count())
                        {
                            categEscolhida = categorias[n - 1];
                            sair = true;
                        }
                        else
                        {
                            Erro($"Escolha um número entre 1 e {categorias.Count()}.");
                        }
                    }
                    else
                    {
                        Erro("Digite apenas o número da categoria.");
                    }
                } while (sair == false);


                // Pedindo o valor do Lançamento
                sair = false;
                do
                {
                    Cabecalho("Novo lançamento");
                    Console.Write("  Valor: R$ ");

                    if (double.TryParse(Console.ReadLine(), out double valor))
                    {
                        if (valor <= 0.0)
                        {
                            Erro("O valor precisa ser maior que zero.");
                        }
                        else
                        {
                            valorEscolhido = valor;
                            sair = true;
                        }
                    }
                    else
                    {
                        Erro("Digite um número, ex.: 45,90.");
                    }
                } while (sair == false);

                Lancamento lancamento = new Lancamento(dataEscolhida, descricaoEscolhida, tipoEscolhido, categEscolhida, valorEscolhido);

                carteira.NovoLancamento(lancamento);
                Sucesso("Lançamento cadastrado!");
                break;

            case Menu.Listar:
                Cabecalho("Lançamentos");
                int pos = 1;
                if (carteira.ListaDeLancamentos().Count() == 0)
                {
                    Console.WriteLine("  Nenhum lançamento cadastrado.");
                }
                else
                {
                    // {texto,-20} alinha à esquerda ocupando 20 espaços; {numero,10} alinha à direita
                    Console.WriteLine($"  {"#",-3} {"Data",-10} | {"Descrição",-20} | {"Tipo",-7} | {"Categoria",-12} | {"Valor",13}");
                    Console.WriteLine("  " + new string('─', 79));
                    foreach (Lancamento l in carteira.ListaDeLancamentos())
                    {
                        Console.WriteLine($"  {pos + ".",-3} {l.Data:dd/MM/yyyy} | {l.Descricao,-20} | {l.Tipo,-7} | {l.Categoria,-12} | R$ {l.Valor,10:F2}");
                        pos++;
                    }
                }
                Pausa();
                break;

            case Menu.Saldo:
                Cabecalho("Saldo");
                double saldo = carteira.Saldo();
                Console.Write("  Saldo atual: ");
                Console.ForegroundColor = saldo >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
                Console.WriteLine($"R$ {saldo:F2}");
                Console.ResetColor();
                Pausa();
                break;

            case Menu.SaldoPorCategoria:
                Cabecalho("Gastos por categoria");
                double[] totalPorCategoria = carteira.SaldoPorCategoria();
                bool mostrouAlguma = false;
                for (int i = 0; i < categorias.Count(); i++)
                {
                    if (totalPorCategoria[i] > 0.0)
                    {
                        Console.WriteLine($"  {categorias[i],-12} R$ {totalPorCategoria[i],10:F2}");
                        mostrouAlguma = true;
                    }
                }
                if (mostrouAlguma == false)
                {
                    Console.WriteLine("  Nenhum valor registrado ainda.");
                }
                Pausa();
                break;

            case Menu.Editar:

                // Sem lançamentos: avisa e volta para o menu
                if (carteira.ListaDeLancamentos().Count() == 0)
                {
                    Cabecalho("Editar lançamento");
                    Console.WriteLine("  Nenhum lançamento cadastrado.");
                    Pausa();
                    break;
                }

                // Escolhendo o lançamento: repete até digitar um número válido
                int escolhido = 0;
                sair = false;
                do
                {
                    Cabecalho("Editar lançamento");
                    pos = 1;
                    Console.WriteLine($"  {"#",-3} {"Data",-10} | {"Descrição",-20} | {"Tipo",-7} | {"Categoria",-12} | {"Valor",13}");
                    Console.WriteLine("  " + new string('─', 79));
                    foreach (Lancamento l in carteira.ListaDeLancamentos())
                    {
                        Console.WriteLine($"  {pos + ".",-3} {l.Data:dd/MM/yyyy} | {l.Descricao,-20} | {l.Tipo,-7} | {l.Categoria,-12} | R$ {l.Valor,10:F2}");
                        pos++;
                    }
                    Console.WriteLine();
                    Console.Write($"  Qual lançamento deseja editar? (1 a {carteira.ListaDeLancamentos().Count()}): ");

                    if (int.TryParse(Console.ReadLine(), out escolhido) && escolhido >= 1 && escolhido <= carteira.ListaDeLancamentos().Count())
                    {
                        sair = true;
                    }
                    else
                    {
                        Erro($"Digite um número entre 1 e {carteira.ListaDeLancamentos().Count()}.");
                    }
                } while (sair == false);

                // Começa com os valores ATUAIS do lançamento escolhido.
                // Se a pessoa apertar só Enter num campo, a variável não muda e o valor antigo é mantido.
                Lancamento atual = carteira.ListaDeLancamentos()[escolhido - 1];
                dataEscolhida = atual.Data;
                descricaoEscolhida = atual.Descricao;
                tipoEscolhido = atual.Tipo;
                categEscolhida = atual.Categoria;
                valorEscolhido = atual.Valor;


                // Editando a data
                sair = false;
                do
                {
                    Cabecalho("Editar lançamento");
                    Console.Write($"  Data [{dataEscolhida:dd/MM/yyyy}] (Enter mantém): ");
                    string textoData = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(textoData))
                    {
                        sair = true;
                    }
                    else if (DateTime.TryParse(textoData, out DateTime data))
                    {
                        dataEscolhida = data;
                        sair = true;
                    }
                    else
                    {
                        Erro("Data inválida. Use o formato dd/MM/aaaa, ex.: 14/12/2026.");
                    }
                } while (sair == false);


                // Editando a descrição (não precisa de laço: Enter mantém, qualquer texto troca)
                Cabecalho("Editar lançamento");
                Console.Write($"  Descrição [{descricaoEscolhida}] (Enter mantém): ");
                string novaDescricao = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(novaDescricao) == false)
                {
                    descricaoEscolhida = novaDescricao;
                }


                // Editando o tipo
                sair = false;
                do
                {
                    Cabecalho("Editar lançamento");
                    Console.WriteLine($"  Tipo atual: {tipoEscolhido}");
                    Console.WriteLine("  [1] Receita");
                    Console.WriteLine("  [2] Despesa");
                    Console.WriteLine();
                    Console.Write("  Escolha (Enter mantém): ");
                    string textoTipo = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(textoTipo))
                    {
                        sair = true;
                    }
                    else if (textoTipo == "1")
                    {
                        tipoEscolhido = "receita";
                        sair = true;
                    }
                    else if (textoTipo == "2")
                    {
                        tipoEscolhido = "despesa";
                        sair = true;
                    }
                    else
                    {
                        Erro("Escolha 1, 2 ou apenas Enter.");
                    }
                } while (sair == false);


                // Editando a categoria
                sair = false;
                do
                {
                    Cabecalho("Editar lançamento");
                    Console.WriteLine($"  Categoria atual: {categEscolhida}");
                    int posCat = 1;
                    foreach (string c in categorias)
                    {
                        Console.WriteLine($"  [{posCat}] {categorias[posCat - 1]}");
                        posCat++;
                    }
                    Console.WriteLine();
                    Console.Write("  Escolha (Enter mantém): ");
                    string textoCategoria = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(textoCategoria))
                    {
                        sair = true;
                    }
                    else if (int.TryParse(textoCategoria, out int novaCategoria) && novaCategoria >= 1 && novaCategoria <= categorias.Count())
                    {
                        categEscolhida = categorias[novaCategoria - 1];
                        sair = true;
                    }
                    else
                    {
                        Erro($"Escolha um número entre 1 e {categorias.Count()}, ou apenas Enter.");
                    }
                } while (sair == false);


                // Editando o valor
                sair = false;
                do
                {
                    Cabecalho("Editar lançamento");
                    Console.Write($"  Valor [R$ {valorEscolhido:F2}] (Enter mantém): R$ ");
                    string textoValor = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(textoValor))
                    {
                        sair = true;
                    }
                    else if (double.TryParse(textoValor, out double novoValor) && novoValor > 0.0)
                    {
                        valorEscolhido = novoValor;
                        sair = true;
                    }
                    else
                    {
                        Erro("Digite um número maior que zero, ex.: 45,90, ou apenas Enter.");
                    }
                } while (sair == false);

                carteira.EditarLancamento(escolhido, dataEscolhida, descricaoEscolhida, tipoEscolhido, categEscolhida, valorEscolhido);
                Sucesso("Edição feita com sucesso!");

                break;

            case Menu.Remover:
                Cabecalho("Remover lançamento");
                if (carteira.ListaDeLancamentos().Count == 0)
                {
                    Console.WriteLine("  Nenhum lançamento cadastrado para remover.");
                    Pausa();
                    break;
                }

                Console.WriteLine($"  {"#",-3} {"Data",-10} | {"Descrição",-20} | {"Tipo",-7} | {"Categoria",-12} | {"Valor",13}");
                Console.WriteLine("  " + new string('─', 79));
                for (int i = 0; i < carteira.ListaDeLancamentos().Count; i++)
                {
                    Lancamento item = carteira.ListaDeLancamentos()[i];
                    Console.WriteLine($"  {(i + 1) + ".",-3} {item.Data:dd/MM/yyyy} | {item.Descricao,-20} | {item.Tipo,-7} | {item.Categoria,-12} | R$ {item.Valor,10:F2}");
                }

                Console.WriteLine();
                Console.WriteLine("  [0] Cancelar e voltar ao menu");
                Console.WriteLine();
                Console.Write("  Número do lançamento a remover: ");

                if (!int.TryParse(Console.ReadLine(), out int escolhaNum))
                {
                    Erro("Digite apenas o número do lançamento.");
                    break;
                }

                if (escolhaNum == 0)
                {
                    break;
                }

                if (escolhaNum < 1 || escolhaNum > carteira.ListaDeLancamentos().Count)
                {
                    Erro($"Escolha um número entre 1 e {carteira.ListaDeLancamentos().Count}.");
                    break;
                }

                Lancamento alvo = carteira.ListaDeLancamentos()[escolhaNum - 1];
                Console.WriteLine();
                Console.WriteLine($"  Selecionado: {alvo.Data:dd/MM/yyyy} - {alvo.Descricao} (R$ {alvo.Valor:F2})");
                Console.Write("  Confirmar remoção? (s/n): ");
                string confirmacao = (Console.ReadLine() ?? "").Trim().ToLower();

                if (confirmacao == "s" || confirmacao == "sim")
                {
                    if (carteira.RemoverLancamento(escolhaNum - 1))
                    {
                        Sucesso("Lançamento removido com sucesso!");
                    }
                    else
                    {
                        Erro("Não foi possível remover o lançamento.");
                    }
                }
                else
                {
                    Console.WriteLine("  Remoção cancelada.");
                    Pausa();
                }
                break;
                
            case Menu.Sair:
                Console.WriteLine();
                Console.WriteLine("  Até logo!");
                break;

            default:
                Erro("Opção inválida! Digite um dos números do menu.");
                break;
        }
    }
    else
    {
        Erro("Entrada inválida! Digite um dos números do menu.");
    }
} while (entrada != "0");


// ===== Funções auxiliares de tela =====
// Ficam no fim do arquivo e podem ser chamadas de qualquer lugar acima.

// Limpa a tela e desenha o cabeçalho com o título da tela atual
void Cabecalho(string titulo)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔════════════════════════════════════════╗");
    Console.WriteLine("║           CONTROLE DE GASTOS           ║");
    Console.WriteLine("╚════════════════════════════════════════╝");
    Console.ResetColor();
    Console.WriteLine($"  » {titulo}");
    Console.WriteLine();
}

// Espera o Enter antes de continuar
void Pausa()
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write("  Pressione Enter para continuar...");
    Console.ResetColor();
    Console.ReadLine();
}

// Mostra uma mensagem de erro em vermelho e espera o Enter
void Erro(string mensagem)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"  ✖ {mensagem}");
    Console.ResetColor();
    Pausa();
}

// Mostra uma mensagem de sucesso em verde e espera o Enter
void Sucesso(string mensagem)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"  ✔ {mensagem}");
    Console.ResetColor();
    Pausa();
}
