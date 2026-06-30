using System;

class ContaInvestimento
{
    public double Saldo { get; private set; }
    private decimal Taxa { get; set; }

    public ContaInvestimento(double capital, decimal taxa)
    {
        Saldo = capital;
        Taxa = taxa;
    }

    public double AplicarJuros()
    {
        double rendimento = Saldo * (double)(Taxa / 100);
        Saldo += rendimento;
        return rendimento;
    }

    public bool Resgatar(double valor)
    {
        if (valor > Saldo)
            return false;

        Saldo -= valor;
        return true;
    }
}
