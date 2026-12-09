# FDS_PL01_FranciscoNeto

Resolução da ficha prática PL01 da unidade curricular FDS, do curso CTESP de Desenvolvimento de Software do ISTEC Porto.

Cada exercício é um projeto de consola independente em C#, com a sua própria pasta e o seu próprio ficheiro `.csproj`.

## Autor

Francisco Neto, estudante do ISTEC Porto.

## Requisitos

- .NET SDK 9.0 ou superior
- Um terminal ou o Visual Studio / VS Code

Para confirmar a versão instalada, corre `dotnet --version`.

## Estrutura do repositório

```
FDS_PL01_FranciscoNeto/
├── FDS_PL01_Ex01/
│   ├── FDS_PL01_Ex01.cs
│   └── FDS_PL01_Ex01.csproj
├── FDS_PL01_Ex02/
├── FDS_PL01_Ex03/
├── FDS_PL01_Ex04/
└── FDS_PL01_Ex05/
```

Todos os projetos usam `net9.0`, com `ImplicitUsings` e `Nullable` ativados, e recorrem a top-level statements, por isso não existe classe `Program` nem método `Main` explícito.

## Como executar

Clona o repositório e entra na pasta.

```bash
git clone https://github.com/francisconeto2026137-istec-porto/FDS_PL01_FranciscoNeto.git
cd FDS_PL01_FranciscoNeto
```

Executa o exercício pretendido a partir da raiz.

```bash
dotnet run --project FDS_PL01_Ex01
dotnet run --project FDS_PL01_Ex02
dotnet run --project FDS_PL01_Ex03
dotnet run --project FDS_PL01_Ex04
dotnet run --project FDS_PL01_Ex05
```

## Exercícios

| Exercício | Tema | Conceitos praticados |
|-----------|------|----------------------|
| Ex01 | Operadores | Aritméticos, lógicos, concatenação e interpolação |
| Ex02 | Validação de idade | `int.TryParse`, `if / else`, validação de intervalo |
| Ex03 | Cálculo de compra com desconto | `decimal`, `CultureInfo`, desconto condicional |
| Ex04 | Menu de opções | `switch`, `default` |
| Ex05 | Orçamento de serviços | `switch`, validação de texto, desconto e suplemento |

### Ex01, Operadores

Declara `a = 14` e `b = 4` e imprime o resultado de várias expressões, sem pedir dados ao utilizador.

Saída esperada

```
3
2
Total: 144
Total: 18
True
True
```

O ponto mais importante do exercício é a diferença entre `"Total: " + a + b`, que concatena os valores como texto e dá `144`, e `$"Total: {a + b}"`, que calcula primeiro a soma e dá `18`. Mostra também que a divisão entre inteiros devolve apenas a parte inteira, e que `%` devolve o resto.

### Ex02, Validação de idade

Pede uma idade, valida a entrada e indica se a pessoa é maior ou menor de idade.

- Rejeita texto que não seja um inteiro
- Rejeita idades fora do intervalo de 0 a 120
- Menos de 18 é "Menor de idade", caso contrário "Maior de idade"

Exemplo

```
Idade: 20
Maior de idade.
```

### Ex03, Compra com desconto

Pede o preço unitário em euros e a quantidade, e calcula o total a pagar.

- Preço válido entre 0 e 500 EUR
- Quantidade válida entre 1 e 20
- Se o subtotal for igual ou superior a 100 EUR, aplica 10% de desconto
- Usa `decimal` em todos os valores monetários, para evitar erros de arredondamento de `double`
- Força a cultura `pt-PT`, pelo que o separador decimal esperado é a vírgula

Exemplo

```
Preço unitário (EUR): 30
Quantidade (1 a 20): 4
Subtotal: 120,00 EUR
Desconto: 12,00 EUR
Total: 108,00 EUR
```

### Ex04, Menu de opções

Mostra um menu com três opções e confirma a escolha com um `switch`.

```
1 - Computador
2 - Portátil
3 - Impressora
```

Qualquer inteiro fora de 1 a 3 devolve "Opção inexistente", e texto que não seja um inteiro é rejeitado antes de chegar ao `switch`.

### Ex05, Orçamento de serviços

Calcula o preço final de um serviço técnico, com desconto de estudante e suplemento de urgência.

| Código | Serviço | Preço base |
|--------|---------|------------|
| 1 | Diagnóstico | 18,00 EUR |
| 2 | Configuração | 25,00 EUR |
| 3 | Instalação | 40,00 EUR |

Regras de preço

- Estudante (`S`) tem 10% de desconto, aplicado apenas ao preço base
- Urgente (`S`) acrescenta 12,00 EUR fixos, sem qualquer desconto
- As respostas S/N aceitam minúsculas e espaços, porque o texto é normalizado com `Trim()` e `ToUpperInvariant()`

Total = preço base, menos desconto, mais suplemento

Exemplo

```
Serviço (1 a 3): 2
Estudante (S/N)? S
Urgente (S/N)? S
Serviço: Configuração
Preço base: 25,00 EUR
Desconto: 2,50 EUR
Urgência: 12,00 EUR
Total: 34,50 EUR
```

## Notas sobre validação

Em todos os exercícios com entrada do utilizador, o programa valida antes de calcular e termina com uma mensagem clara se a entrada for inválida. Não há ciclos de repetição, por isso, perante uma entrada errada, é preciso voltar a executar o programa.

## Licença

Trabalho académico, sem licença definida.
