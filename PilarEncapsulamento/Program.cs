public class ContaBancaria
{
    private decimal saldo;
    //propriedade que pode ser acessada fora do contexto criação, mas que tenha realação direta - classes filhas
    protected decimal poupanca;

    public void Depositar(decimal dinheiro)
    {
        saldo += dinheiro;
    }
    public void sacar(decimal dinheiro)
    {
        saldo -= dinheiro;
    }
    public void consultarSaldo()
    {
        Console.WriteLine(saldo);
    }

    public class Contadigital : ContaBancaria
    {
        public void GuardarDinheiroPoupanca(decimal dinheiro)
        {
            poupanca += dinheiro;
        }
    }
    // configuração padrão
}    
class Program
{
        static void Main()
    {
        ContaBancaria conta = new ContaBancaria();
        conta.saldo = 5.99;
    }
}