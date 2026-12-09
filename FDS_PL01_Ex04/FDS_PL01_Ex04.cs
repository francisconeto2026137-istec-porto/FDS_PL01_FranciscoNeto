Console.WriteLine("1 - Computador");
Console.WriteLine("2 - Portátil");
Console.WriteLine("3 - Impressora");
Console.Write("Opção: ");

if (!int.TryParse(Console.ReadLine(), out int opcao))
{
    Console.WriteLine("Opção inválida: escreve um inteiro.");
    return;
}

switch (opcao)
{
    case 1:
        Console.WriteLine("Computador");
        break;
    case 2:
        Console.WriteLine("Portátil");
        break;
    case 3:
        Console.WriteLine("Impressora");
        break;
    default:
        Console.WriteLine("Opção inexistente.");
        break;
}