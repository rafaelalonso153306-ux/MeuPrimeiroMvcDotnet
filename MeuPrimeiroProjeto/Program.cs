// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
//camelcase = nomeVariavel
//PascalCase = NomeVarial 
// tipoDeDado nomeVariavel = valorDaVariavel
string nome = "Rafael Alonso";

int numeroInteiro = 1;
double preco = 5.60;
float altura = 1.80f;
bool boleanos = true;
char character = 'A';
////////////////////////////////////////
////////////////////////////////////////
Console.WriteLine(nome);
Console.WriteLine("soma :"+ (1 + 2));
Console.WriteLine("subtração :"+ (1 - 2));
Console.WriteLine("divisão :"+ (1 / 2));
Console.WriteLine("Multiplicação :"+ (1 * 2));

//////////////////////////
///
// ==>Atribuição
// == =>Comparação 
// === =>Comparar valor de um tipo de dado

//Comparar 2 valores, para ver se são iguais
Console.WriteLine(5 == 5);

//operador de diferença (!=)
//comparar 2 valores, para ver se não há igualdade
Console.WriteLine(5 != 5);

//Operador de maior que (>)
//Comparar se um valor é maior de que outro 
Console.WriteLine(5 > 5);

//Operador de menor que (<)
//Comparar se um valor é menor de que outro 
Console.WriteLine(5 < 5);

//Operador maior ou igual (>=)
//Comparar se um valor é maior ou igual do que outro
Console.WriteLine(5 >= 5);

//Operador menor ou igual (<=)
//Comparar se um valor é menor ou igual do que outro
Console.WriteLine(5 <= 5);
////////////////////////
/*OPRADORES LOGICOS*/
// && (e) -- || (ou) 
//! (não ou oposto)

Console.WriteLine(5 == 5 && 8 == 8); // true && true => (true)
Console.WriteLine(5 == 5 && 18 == 8); // true && false => (false)
Console.WriteLine(5 == 15 && 18 == 8); // false && false => (false)

Console.WriteLine(2 == 2 || 3 == 3); // true || true => (true)
Console.WriteLine(2 == 4 || 3 == 3); // false || true => (true)
Console.WriteLine(2 == 4 || 3 == 9); // false || false => (false)
Console.WriteLine(!true == false);
Console.WriteLine(!(2 == 2 || 3 == 3));

//////////////////////////////////
bool noite = true;
if (noite)
{
    Console.WriteLine("Agora é de noite!");
}
else
{
    Console.WriteLine("Agora é de dia!");
}

var idade = 20;
if (idade < 18)
{
    Console.WriteLine("Pessoa é menor de idade");
}
else if (idade >= 18 && idade < 21)
{
    Console.WriteLine("Maior de idade mas nao de maioridade penal");
}
else
{
    Console.WriteLine("maior de idade legal");
}

// Se ... senão 
if (noite) 
{
    Console.WriteLine("Agora é de noite");
}
else
{
    Console.WriteLine("Agora é de dia");
}
// mesma condição em if ternario 
var condicao = (noite) ? "Agora é de noite!" : "Agora é de dia";


////////////////////////////
int diaSemana = 1;
switch (diaSemana)
{
    case 1:
        Console.WriteLine("domingo");
        break;
    case 2:
        Console.WriteLine("segunda-feira");
        break;
    case 3:
        Console.WriteLine("terça-feira");
        break;
    case 4:
        Console.WriteLine("quarta-feira");
        break;
    case 5:
        Console.WriteLine("quinta-feira");
        break;
    case 6:
        Console.WriteLine("sexta-feira");
        break;
    case 7:
        Console.WriteLine("sabado");
        break;
    default:
        Console.WriteLine("Dia da semana invalido");
        break;
}


///////////////////////////
/// Enquanto == While
int numero = 1;
while (numero < 10)
{
    Console.WriteLine(numero);
    numero = numero + 1; //numero++
}
///////////////////////////
int numero02 = 1;
do
{
    Console.WriteLine(numero02);
    numero02 = numero02 + 1;
}
 while (numero02 < 10);
 ///////////////////
 //for(/*valor inicial; condição; processamento)
 for(int valor = 0; valor< 10; valor++)
 {
    Console.WriteLine(valor);
 }
 /////////////////////////////////////////
 /* FUNÇÃO QUE RETONA UM VALOR */
 static string InformarNome (string nome)
{
   return nome;
}
Console.WriteLine(InformarNome("Rafael Alonso"));

/* FUNÇÃO SEM RETORNO DE NADA*/
void SomarValores(int numero01, int numero02)
{
    Console.WriteLine(numero01 + numero02);
}
SomarValores(10, 20);
////////////////////////////////////////////
int[] arrayNumeros = new int[3];
arrayNumeros[0] = 1;
arrayNumeros[1] = 2;
arrayNumeros[2] = 3;

string[] nomes = { "Lucas", "Ana", "Carlos", };
Console.WriteLine(nomes);

//////////////////////////////////////////////
int[,] matrizNumeros = new int[3, 3];
matrizNumeros[0, 0] = 1;
matrizNumeros[0, 1] = 2;
matrizNumeros[0, 2] = 3;

matrizNumeros[1, 0] = 4;
matrizNumeros[1, 1] = 5;
matrizNumeros[1, 2] = 6;

matrizNumeros[2, 0] = 7;
matrizNumeros[2, 1] = 8;
matrizNumeros[2, 2] = 9;