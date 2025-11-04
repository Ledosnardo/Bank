using BancoCompleto.Enums;
using BancoCompleto.Interfaces;

namespace BancoCompleto.Models
{
    public class ContaPoupanca : Conta, IRentavel
    {
        private const double TaxaRendimento = 0.005; // 0.5% ao mês

        public ContaPoupanca(int numero, Cliente titular)
            : base(numero, titular, TipoConta.Poupanca) { }

        public void Render()
        {
            double rendimento = Saldo * TaxaRendimento;
            Saldo += rendimento;
            RegistrarTransacao(new Transacao(TipoTransacao.Deposito, rendimento, "Rendimento mensal"));
        }
    }
}
