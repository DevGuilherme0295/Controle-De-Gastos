using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ControleDeGastos;

Console.WriteLine($"=== SEJA BEM VINDO AO SEU 'CONTROLE DE GASTOS' ===");
Console.WriteLine($"Pressione Enter para continuar...");
Console.ReadLine();

string entrada;
do
{
    Console.Clear();
    Console.WriteLine($"=== CONTROLE DE GASTOS ===");
    Console.WriteLine($"1 - Novo lançamento | 2 - Listar | 3 - Saldo | 4 - Por categoria\n5 - Editar | 6 - Remover | 0 - Sair");
    entrada = Console.ReadLine();

    if(Menu.TryParse(entrada, out Menu numero))
    {
        Console.WriteLine($"Escolha: {numero}");

        switch (numero)
        {
            case Menu.NovoLancamento:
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
                Console.WriteLine($"Pressione Enter para continuar...");
                Console.ReadLine();
                break;
        }
    }
    else
    {
        Console.WriteLine($"Entrada inválida!");
        Console.WriteLine($"Pressione Enter para continuar...");
        Console.ReadLine();
    }
} while (entrada != "0");
