
public class Calculadora
{
    //propriedades (Atributos)
    public float numero01;

    public float numero02;

    //Métodos (comportamentos)
    public float Somar()
    {
        Console.WriteLine(numero01 + numero02);
         return numero01 + numero02;
    }
    public float Subtrair()
    {
        Console.WriteLine(numero01 - numero02);
         return numero01 - numero02;
    }
    public float Dividir()
    {
        //Math.Round arredonda as casas decimais para 2 casas
         Console.WriteLine(Math.Round (numero01 / numero02, 2));
         return numero01 / numero02;
    }
     public float Multiplicar()
    {
         Console.WriteLine(numero01 * numero02);
         return numero01 * numero02;
    }
}

/*configurar o ambiente de execução*/

class Program
{
    static void Main()
    {
        /*iniciando o uso da classe para criar objetos*/

        //Instanciar (criar) uma variavel de padrão CLASSE CALCULADORA
        //Calculadora calculadora = new Calculadora();
        //Atribuindo os valores das propridades do objeto de calculadora
        // calculadora.numero01 = 10;
        // calculadora.numero02 = 11;
        //executamos os metodos contidos na calculadora 
        //calculadora.Somar();
        // calculadora.Subtrair();
        // calculadora.Dividir();
        // calculadora.Multiplicar();

        //Instanciar (criar) uma variavel de padrão CLASSE CALCULADORA
        Calculadora calculadora = new Calculadora();

        Console.WriteLine("bem vindo(a)ao sistema de Calculadora");
        Console.WriteLine();

        Console.WriteLine("Digite o primeiro numero:");
        calculadora.numero01  = float.Parse (Console.ReadLine() );
        
        Console.WriteLine("Digite o segundo numero:");
        calculadora.numero02  = float.Parse (Console.ReadLine() );

        Console.WriteLine(@"Escolha a sua operação matematica:
            1 - Somar
            2 - Subtrair
            3 - Dividir
            4 - Multiplicar
            ");
            int opcaoCalculadora = int.Parse(Console.ReadLine());
            switch( opcaoCalculadora )
            {
                case 1:
                    calculadora.Somar();
                    break;
                case 2:
                    calculadora.Subtrair();
                    break;
                case 3:
                    calculadora.Dividir();
                    break;
                case 4:
                    calculadora.Multiplicar();
                    break;        
            }
    }
}