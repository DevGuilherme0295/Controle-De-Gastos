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
        
        
        public Lancamento(string descricao, double valor, DateTime data, string categoria, string tipo)
        {
            Descricao = descricao;
            Valor = valor;
            Data = data;
            Categoria = categoria;
            Tipo = tipo;
        }
    }
}