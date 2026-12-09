using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

Console.Write("Serviço (1–3): ");
if (!int.TryParse(Console.ReadLine(), out int codigo))
{
    Console.WriteLine("Erro no serviço: escreve um inteiro.");
    return;
}

string servico;
decimal precoBase;
switch (codigo)
{
    case 1:
        servico = "Diagnóstico";
        precoBase = 18m;
        break;
    case 2:
        servico = "Configuração";
        precoBase = 25m;
        break;
    case 3:
        servico = "Instalação";
        precoBase = 40m;
        break;
    default:
        Console.WriteLine("Erro no serviço: código inexistente.");
        return;
}

Console.Write("Estudante (S/N)? ");
string estudante = Console.ReadLine() ?? "";
estudante = estudante.Trim();
estudante = estudante.ToUpperInvariant();
if (estudante != "S" && estudante != "N")
{
    Console.WriteLine("Resposta inválida: usa S ou N.");
    return;
}

Console.Write("Urgente (S/N)? ");
string urgente = Console.ReadLine() ?? "";
urgente = urgente.Trim();
urgente = urgente.ToUpperInvariant();
if (urgente != "S" && urgente != "N")
{
    Console.WriteLine("Resposta inválida: usa S ou N.");
    return;
}

decimal desconto = 0m;
if (estudante == "S")
{
    desconto = precoBase * 0.10m;   // só sobre o preço base
}

decimal suplemento = 0m;
if (urgente == "S")
{
    suplemento = 12m;               // fixo, sem desconto
}

decimal total = precoBase - desconto + suplemento;

Console.WriteLine($"Serviço: {servico}");
Console.WriteLine($"Preço base: {precoBase:F2} EUR");
Console.WriteLine($"Desconto: {desconto:F2} EUR");
Console.WriteLine($"Urgência: {suplemento:F2} EUR");
Console.WriteLine($"Total: {total:F2} EUR");