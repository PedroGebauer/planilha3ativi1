using System;

class Program
{
    static void Main()
    {
        double capital = LerDouble("Valor Inicial: ");
        decimal taxa = LerDecimal("Taxa (% ao mês): ");
        int meses = LerInteiro("Período (meses): ");

        ContaInvestimento conta = new(capital, taxa);
        double rendimentoLiquidoAcumulado = 0;

        Console.WriteLine("\n---------------------------------------------------------------------------------");
        Console.WriteLine($"| {"Mês",-5} | {"Rendimento",-12} | {"Rend. Líquido",-14} | {"Resgate",-12} | {"Saldo",-12} |");
        Console.WriteLine("---------------------------------------------------------------------------------");

        for (int i = 0; i < meses; i++)
        {
            double rendimento = conta.AplicarJuros();
            rendimentoLiquidoAcumulado += rendimento;

            double valorResgate = 0;

            Console.Write($"\nDeseja resgatar no mês {i + 1}? ");
            string? resposta = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(resposta))
            {
                resposta = resposta.ToLower();
            }

            if (resposta == "sim")
            {
                Console.Write("Valor: ");
                valorResgate = LerDouble("");

                if (!conta.Resgatar(valorResgate))
                {
                    Console.WriteLine("Saldo insuficiente! Nenhum valor retirado.");
                    valorResgate = 0;
                }
            }

            Console.WriteLine(
                $"| {i + 1,-5} | {rendimento,-12:F2} | {rendimentoLiquidoAcumulado,-14:F2} | {valorResgate,-12:F2} | {conta.Saldo,-12:F2} |"
            );
        }

        Console.WriteLine("---------------------------------------------------------------------------------");
        Console.WriteLine("\nPrograma encerrado.");
    }

    static double LerDouble(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();
            if (double.TryParse(entrada, out double valor))
            {
                return valor;
            }

            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }

    static decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();
            if (decimal.TryParse(entrada, out decimal valor))
            {
                return valor;
            }

            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }

    static int LerInteiro(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int valor))
            {
                return valor;
            }

            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }
}

class ContaInvestimento
{
    public double Saldo { get; private set; }
    private readonly decimal taxaMensal;

    public ContaInvestimento(double capitalInicial, decimal taxaMensal)
    {
        Saldo = capitalInicial;
        this.taxaMensal = taxaMensal;
    }

    public double AplicarJuros()
    {
        decimal rendimentoDecimal = (decimal)Saldo * taxaMensal / 100m;
        double rendimento = (double)rendimentoDecimal;
        Saldo += rendimento;
        return rendimento;
    }

    public bool Resgatar(double valor)
    {
        if (valor > Saldo)
        {
            return false;
        }

        Saldo -= valor;
        return true;
    }
}