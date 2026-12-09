// Ex02
Console.Write("Idade: ");
bool leu = int.TryParse(Console.ReadLine(), out int idade);
if (!leu)
{
    Console.WriteLine("Idade inválida: escreve um inteiro.");
    return;
}

if (idade < 0 || idade > 120)
{
    Console.WriteLine("Idade fora do intervalo 0–120.");
    return;
}

if (idade < 18)
{
    Console.WriteLine("Menor de idade.");
}
else
{
    Console.WriteLine("Maior de idade.");
}
