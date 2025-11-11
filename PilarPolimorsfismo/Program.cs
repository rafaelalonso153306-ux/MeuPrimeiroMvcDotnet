//Pegar a mesma função de Emitirsom da classe animal 
public class Cachorro : Animal
{
    public override void EmitirSom(string fala)
    {
        Console.WriteLine(fala);
    }
}

public class Cachorro : Animal
{
    public override void EmitirSom()
    {
        Console.WriteLine("Au auuu");
    }
}
public class Gato : Animal
{
    //Pegando a função Emitirsom da classe Animal, e mudando o seu comportamento
    public override void EmitirSom()
    {
        Console.WriteLine("miauuu");
    }
}
/* PADRAO DA CONFIGURAÇÃO DO PROJETO*/
class Program
{
    static void Main()
    {
        Animal animal = new Animal();
        animal.EmitirSom;
        Cachorro cachorro = new Animal();
        cachorro.EmitirSom("Auuuuuu auuuuuuu");
        
        Gato gato = new Gato();
        gato.EmitirSom();
    }
}