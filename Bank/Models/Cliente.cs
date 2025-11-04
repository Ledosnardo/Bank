using BancoCompleto.Interfaces;

namespace BancoCompleto.Models
{
    public class Cliente : IAutenticavel
    {
        public string Nome { get; private set; }
        public string CPF { get; private set; }
        private string Senha { get; set; }

        public Cliente(string nome, string cpf, string senha)
        {
            Nome = nome;
            CPF = cpf;
            Senha = senha;
        }

        public bool Autenticar(string senha)
        {
            return Senha == senha;
        }

        public override string ToString()
        {
            return $"{Nome} ({CPF})";
        }
    }
}
