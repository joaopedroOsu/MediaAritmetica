Console.WriteLine("Média Aritmética de 3 números");
double nota1, nota2, nota3, media;

Console.Write("Digite o primeiro número:");
nota1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Digite o segundo número:");
nota2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Digite o terceiro número:");
nota3 = Convert.ToDouble(Console.ReadLine());
media = (nota1 + nota2 + nota3) / 3;
Console.Write($"Média:{media:N1}");