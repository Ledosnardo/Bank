using System;
using BancoCompleto.Enums;

namespace BancoCompleto.Models
{
    public class Transacao
    {
        public DateTime Data { get; private set; }
        public TipoTransacao Tipo { get; private set; }
        public double Valor { get; private set; }
        public string Descricao { get; private set; }

        public Transacao(TipoTransacao tipo, double valor, string descricao)
        {
            Data = DateTime.Now;
            Tipo = tipo;
            Valor = valor;
            Descricao = descricao;
        }

        public override string ToString()
        {
            return $"{Data:G} - {Tipo} - {Valor:C} - {Descricao}";
        }
    }
}
