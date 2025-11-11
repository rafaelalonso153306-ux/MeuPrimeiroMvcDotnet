public class Veiculo
{
    public string Marca;

    public void LigarMotor()
    {
        Console.WriteLine("Veículo ligado!");
    }
}
//Classe carro vai herdar os comportamentos  e propriedades de veiculo 
public class Carro : Veiculo
{
    public int quantidadePortas;
}
public class Moto : Veiculo
{
    public int cilindradas;
}
/* Configuração do projeto*/
class Program
{
    static void Main()
    {
        Carro meuCarro = new Carro();
        meuCarro.quantidadePortas = 2;
        meuCarro.Marca = "Honda Civic";
        meuCarro.LigarMotor();

        Moto minhaMoto = new Moto();
        minhaMoto.cilindradas = 300;
        minhaMoto.Marca = "Harley";
        minhaMoto.LigarMotor();
    }
} 