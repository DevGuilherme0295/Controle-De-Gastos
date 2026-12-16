using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleDeGastos
{
    public class Carteira
    {
        public List<Lancamento> lancamentos { get; set; } = new List<Lancamento>();


        public void NovoLancamento(Lancamento l)
        {
            lancamentos.Add(l);
        }

        public List<Lancamento> ListarLancamentos()
        {
            return lancamentos;
        }

        public double Saldo()
        {
            // Some as receitas, subtraia as despesas
            return 0.0;
        }

        public double SaldoPorCategoria()
        {
            // Somar as receitas e despesas por categoria 
            return 0.0;
        }

        public void EditarLancamento(int i)
        {
            
        }

    }
}