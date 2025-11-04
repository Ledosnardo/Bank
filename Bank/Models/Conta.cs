using System;
using System.Collections.Generic;
using BancoCompleto.Enums;
using BancoCompleto.Interfaces;

namespace BancoCompleto.Models
{
    public abstract class Conta : ITransacionavel
    {
        public int Numero { get; private set; }
        public Cliente Titular { get; private set; }
        public double Saldo { get; protected set; }
        public TipoConta Tipo { get; private set; }
        public StatusConta Status { get; private set; }
        protected List<Transacao> Historico = new List<Transacao>();

        public Conta(int numero, Cliente titular, TipoConta tipo)
        {
            Numero = numero;
            Titular = titular;
            Tipo = tipo;
            Status = StatusConta.Ativa;
        }

        public virtual void Depositar(double valor)
        {
            if (valor <= 0) throw new ArgumentException("Valor inválido!");
            Saldo += valor;
            RegistrarTransacao(new Transacao(TipoTransacao.Deposito, valor, "Depósito realizado"));
        }

        public virtual void Sacar(double valor)
        {
            if (valor <= 0) throw new ArgumentException("Valor inválido!");
            if (Saldo < valor) throw new InvalidOperationException("Saldo insuficiente!");
            Saldo -= valor;
            RegistrarTransacao(new Transacao(TipoTransacao.Saque, valor, "Saque realizado"));
        }

        public virtual void Transferir(ITransacionavel destino, double valor)
        {
            Sacar(valor);
            destino.Depositar(valor);
            RegistrarTransacao(new Transacao(TipoTransacao.Transferencia, valor, "Transferência realizada"));
        }

        protected void RegistrarTransacao(Transacao transacao)
        {
            Historico.Add(transacao);
        }

        public void MostrarExtrato()
        {
            Console.WriteLine($"\n=== Extrato da Conta {Numero} ({Titular.Nome}) ===");
            foreach (var t in Historico)
                Console.WriteLine(t);
            Console.WriteLine($"Saldo Atual: {Saldo:C}\n");
        }

        public override string ToString()
        {
            return $"Conta {Numero} - {Titular.Nome} - Tipo: {Tipo} - Status: {Status} - Saldo: {Saldo:C}";
        }
    }
}
