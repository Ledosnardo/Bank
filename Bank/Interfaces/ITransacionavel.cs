namespace BancoCompleto.Interfaces
{
    public interface ITransacionavel
    {
        void Depositar(double valor);
        void Sacar(double valor);
        void Transferir(ITransacionavel destino, double valor);
    }
}
