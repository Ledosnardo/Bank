using System;
using BancoCompleto.Models;
using BancoCompleto.Enums;
using static System.Net.Mime.MediaTypeNames;

namespace BancoCompleto
{
    class Program
    {
        static void Main()
        {
            Banco banco = new Banco();

            Cliente leo = new Cliente("Leonardo", "111.222.333-44", "1234");
            Cliente maria = new Cliente("Maria", "555.666.777-88", "abcd");

            Conta conta1 = new ContaCorrente(1001, leo);
            Conta conta2 = new ContaPoupanca(2001, maria);

            banco.AdicionarConta(conta1);
            banco.AdicionarConta(conta2);

            Console.WriteLine(leo.Autenticar("1234") ? "Login de Leonardo OK!" : "Falha no login!");

            conta1.Depositar(1000);
            conta2.Depositar(800);

            conta1.Transferir(conta2, 200);

            ((ContaPoupanca)conta2).Render();

            //banco.ListarContas();

            //conta1.MostrarExtrato();
            //conta2.MostrarExtrato();
        }
    }
}
