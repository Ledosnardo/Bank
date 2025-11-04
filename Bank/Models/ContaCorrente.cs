using BancoCompleto.Enums;

namespace BancoCompleto.Models
{
    public class ContaCorrente : Conta
    {
        private const double TaxaOperacao = 1.50;

        public ContaCorrente(int numero, Cliente titular)
            : base(numero, titular, TipoConta.Corrente) { }

        public override void Sacar(double valor)
        {
            double total = valor + TaxaOperacao;
            base.Sacar(total);
        }
    }
}
