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

        public List<Lancamento> ListaDeLancamentos()
        {
            return lancamentos;
        }

        public double Saldo()
        {
            double saldo = 0.0;
            foreach(Lancamento l in lancamentos)
            {
                if(l.Tipo == "receita")
                {
                    saldo = saldo + l.Valor;
                }
                else
                {
                    saldo = saldo - l.Valor;
                }
            }
            return saldo;
        }

        public double[] SaldoPorCategoria()
        {
            double[] saldoPCat = new double[6];
            saldoPCat[0] = 0.0;
            saldoPCat[1] = 0.0;
            saldoPCat[2] = 0.0;
            saldoPCat[3] = 0.0;
            saldoPCat[4] = 0.0;
            saldoPCat[5] = 0.0;
            foreach(Lancamento l in lancamentos)
            {
                // Ignora receitas, pois nao sao gastos
                if (l.Tipo == "receita")
                {
                    continue;
                }
                if(l.Categoria == "Salário")
                {
                    saldoPCat[0] += l.Valor;
                }
                else if(l.Categoria == "Alimentação")
                {
                    saldoPCat[1] += l.Valor;                    
                }
                else if(l.Categoria == "Transporte")
                {
                    saldoPCat[2] += l.Valor;
                }
                else if(l.Categoria == "Moradia")
                {
                    saldoPCat[3] += l.Valor;
                }
                else if(l.Categoria == "Lazer")
                {
                    saldoPCat[4] += l.Valor;
                }
                else
                {
                    saldoPCat[5] += l.Valor;
                }
            }
            return saldoPCat;
        }

        public bool RemoverLancamento(int indice)
        {
            if (indice < 0 || indice >= lancamentos.Count)
            {
                return false;
            }

            lancamentos.RemoveAt(indice);
            return true;
        }
        public void EditarLancamento(int pos, DateTime data, string descricao, string tipo, string categoria, double valor)
        {
            Lancamento editado = lancamentos[pos - 1];
            editado.Data = data;
            editado.Descricao = descricao;
            editado.Tipo = tipo;
            editado.Categoria = categoria;
            editado.Valor = valor;
        }
       

    }
}