static void SomarNumeros(double n1, double n2)
{
    double resultado = n1 + n2;

    Console.WriteLine(resultado.ToString());
}

SomarNumeros(35.5, 17.5);


static double CalcIMC(double peso, double altura)
{
    double IMC = peso / Math.Pow(altura, 2);

    return IMC;
}
double resuladotIMC = CalcIMC(88, 1.8);

Console.WriteLine(resuladotIMC.ToString("n2"));

static void SituacaoIMC(double IMC)
{
    if (IMC < 19.1)
    {
        Console.WriteLine("Abaixo do Peso");
    }
    else if (IMC > 19.1 && IMC < 25.3) ;
    {
        Console.WriteLine("Peso Ideal");
    }
    else if (IMC >= 25.3 && IMC <= 32.2)
    {
        Console.WriteLine("Sobrepeso");
    }
    else
    {
        Console.WriteLine("Voce é obeso");
    }
}