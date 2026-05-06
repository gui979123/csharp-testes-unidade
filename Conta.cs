using System;

namespace BancoApp
{
    public class Conta
    {
        public string Titular { get; private set; }
        public decimal Saldo { get; private set; }

        public Conta(string titular, decimal saldoInicial)
        {
            if (string.IsNullOrWhiteSpace(titular))
                throw new ArgumentException("Titular eh obrigatorio.");
            if (saldoInicial < 0)
                throw new ArgumentException("Saldo inicial nao pode " +
                    "ser negativo.");

            Titular = titular;
            Saldo = saldoInicial;
        }

        public void Depositar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("Valor de deposito invalido.");
            Saldo += valor;
        }

        public void Sacar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("Valor de saque invalido.");
            if (valor > Saldo)
                throw new InvalidOperationException("Saldo insuficiente.");
            Saldo -= valor;
        }
    }
}
