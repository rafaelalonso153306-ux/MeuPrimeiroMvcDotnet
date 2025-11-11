public abstract class FormaGeometrica
{
    //quando existe uma propriedade abstrata, ele precisa ser referenciada 
    public abstract decimal Area;
}
public class Quadrado : FormaGeometrica
{
    public Quadrado(decimal valorLargura, decimal valorAltura);
    public decimal largura;
    public decimal altura;
    public override decimal Area => (largura * altura);

}
// CONFIGURAÇÃO PADRÃO
class Program
{
    static void Main()
    {
        FormaGeometrica forma = new FormaGeometrica();
        Quadrado quadrado = new Quadrado();
        Quadrado.largura = 12;
        Quadrado.altura = 15;
        Quadrado.Area = quadrado.
        largura * quadrado.altura; 
    }
}
// uma clase abstrata nunca gera um objeto
