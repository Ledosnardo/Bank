using System;
using System.Collections.Generic;

namespace BancoCompleto.Models
{
    public class Banco
    {
        private List<Conta> _contas = new List<Conta>();

        public void AdicionarConta(Conta conta) => _contas.Add(conta);

        public Conta BuscarConta(int numero) => _contas.Find(c => c.Numero == numero);

        public void ListarContas()
        {
            Console.WriteLine("\n=== Contas Registradas ===");
            foreach (var conta in _contas)
                Console.WriteLine(conta);
        }
    }
}
