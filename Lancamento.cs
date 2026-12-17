using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleDeGastos
{
    public class Lancamento
    {
        public string Descricao { get; set; }
        public double Valor { get; set; }     // sempre positivo
        public DateTime Data { get; set; }
        public string Categoria { get; set; }
        public string Tipo { get; set; }      // "receita" ou "despesa"
        
        
        public Lancamento(DateTime data, string descricao, string tipo, string categoria, double valor)
        {
            Descricao = descricao;
            Valor = valor;
            Data = data;
            Tipo = tipo;
            Categoria = categoria;
        }
    }
}