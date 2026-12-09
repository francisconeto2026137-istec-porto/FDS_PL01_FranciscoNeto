using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

Console.Write("Preço unitário (EUR): ");
if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
{
    Console.WriteLine("Preço inválido.");
    return;
}
if (preco < 0m || preco > 500m)
{
    Console.WriteLine("Preço fora do intervalo 0–500 EUR.");
    return;
}

Console.Write("Quantidade (1–20): ");
if (!int.TryParse(Console.ReadLine(), out int quantidade))
{
    Console.WriteLine("Quantidade inválida.");
    return;
}
if (quantidade < 1 || quantidade > 20)
{
    Console.WriteLine("Quantidade fora do intervalo 1–20.");
    return;
}

decimal subtotal = preco * quantidade;
decimal desconto = 0m;
if (subtotal >= 100m)
{
    desconto = subtotal * 0.10m;
}
decimal total = subtotal - desconto;

Console.WriteLine($"Subtotal: {subtotal:F2} EUR");
Console.WriteLine($"Desconto: {desconto:F2} EUR");
Console.WriteLine($"Total: {total:F2} EUR");