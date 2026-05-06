using Microsoft.VisualStudio.TestTools.UnitTesting;
using BancoApp;
using System;

namespace BancoApp.Tests
{
    [TestClass]
    public class ContaTests
    {
        [TestMethod]
        public void Conta_DeveSerCriadaComTitularESaldoValidos()
        {
            // Arrange
            string titular = "Maria";
            decimal saldoInicial = 100m;

            // Act
            Conta conta = new Conta(titular, saldoInicial);

            // Assert
            Assert.AreEqual("Maria", conta.Titular);
            Assert.AreEqual(100m, conta.Saldo);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Conta_DeveLancarExcecao_QuandoTitularVazio()
        {
            new Conta("", 100m);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Conta_DeveLancarExcecao_QuandoSaldoNegativo()
        {
            new Conta("Joao", -10m);
        }

        [TestMethod]
        public void Depositar_DeveAumentarSaldoCorretamente()
        {
            Conta c = new Conta("Joao", 100m);
            c.Depositar(50m);
            Assert.AreEqual(150m, c.Saldo);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Depositar_DeveLancarExcecao_QuandoValorInvalido()
        {
            Conta c = new Conta("Joao", 100m);
            c.Depositar(0m);
        }

        [TestMethod]
        public void Sacar_DeveReduzirSaldoCorretamente()
        {
            Conta c = new Conta("Joao", 200m);
            c.Sacar(50m);
            Assert.AreEqual(150m, c.Saldo);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Sacar_DeveLancarExcecao_QuandoSaldoInsuficiente()
        {
            Conta c = new Conta("Joao", 30m);
            c.Sacar(100m);
        }
    }
}
