using System;

class Program
{
    /// <summary>
    /// Soma dois números inteiros.
    /// </summary>
    /// <param name="numero1">Primeiro número.</param>
    /// <param name="numero2">Segundo número.</param>
    /// <returns>A soma de numero1 e numero2.</returns>
    public static int AddNumbers(int numero1, int numero2)
    {
        return numero1 + numero2;
    }

    /// <summary>
    /// Retorna uma saudação personalizada para o usuário.
    /// </summary>
    /// <param name="nome">Nome do usuário.</param>
    /// <returns>Mensagem de saudação.</returns>
    public static string Saudacao(string nome)
    {
        return "Olá, " + nome + "! Bem-vindo!";
    }

    /// <summary>
    /// Calcula a área de um retângulo.
    /// </summary>
    /// <param name="comprimento">Comprimento do retângulo.</param>
    /// <param name="largura">Largura do retângulo.</param>
    /// <returns>A área do retângulo.</returns>
    public static double CalculateRectangleArea(double comprimento, double largura)
    {
        return comprimento * largura;
    }

    /// <summary>
    /// Calcula a área de um triângulo.
    /// </summary>
    /// <param name="baseValor">Base do triângulo.</param>
    /// <param name="altura">Altura do triângulo.</param>
    /// <returns>A área do triângulo.</returns>
    public static double CalculateTriangleArea(double baseValor, double altura)
    {
        return (baseValor * altura) / 2;
    }

    /// <summary>
    /// Multiplica dois números inteiros.
    /// </summary>
    /// <param name="x">Primeiro número inteiro.</param>
    /// <param name="y">Segundo número inteiro.</param>
    /// <returns>O produto de x e y.</returns>
    public static int Multiply(int x, int y)
    {
        return x * y;
    }

    /// <summary>
    /// Multiplica dois números decimais.
    /// </summary>
    /// <param name="x">Primeiro número decimal.</param>
    /// <param name="y">Segundo número decimal.</param>
    /// <returns>O produto de x e y.</returns>
    public static double Multiply(double x, double y)
    {
        return x * y;
    }

    static void Main(string[] args)
    {
        // O nome do usuário
        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine();
        Console.WriteLine(Saudacao(nome));

        // soma
        Console.Write("Digite o primeiro número inteiro para soma: ");
        int num1 = int.Parse(Console.ReadLine());
        Console.Write("Digite o segundo número inteiro para soma: ");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Resultado da soma: " + AddNumbers(num1, num2));

        // área do retângulo
        Console.Write("Digite o comprimento do retângulo: ");
        double comprimento = double.Parse(Console.ReadLine());
        Console.Write("Digite a largura do retângulo: ");
        double largura = double.Parse(Console.ReadLine());
        Console.WriteLine("Área do retângulo: " + CalculateRectangleArea(comprimento, largura));

        // área do triângulo
        Console.Write("Digite a base do triângulo: ");
        double baseValor = double.Parse(Console.ReadLine());
        Console.Write("Digite a altura do triângulo: ");
        double altura = double.Parse(Console.ReadLine());
        Console.WriteLine("Área do triângulo: " + CalculateTriangleArea(baseValor, altura));

        // multiplicação int
        Console.Write("Digite o primeiro número inteiro para multiplicação: ");
        int multInt1 = int.Parse(Console.ReadLine());
        Console.Write("Digite o segundo número inteiro para multiplicação: ");
        int multInt2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Resultado da multiplicação (int): " + Multiply(multInt1, multInt2));

        // multiplicação double
        Console.Write("Digite o primeiro número decimal para multiplicação: ");
        double multDouble1 = double.Parse(Console.ReadLine());
        Console.Write("Digite o segundo número decimal para multiplicação: ");
        double multDouble2 = double.Parse(Console.ReadLine());
        Console.WriteLine("Resultado da multiplicação (double): " + Multiply(multDouble1, multDouble2));
    }
}
