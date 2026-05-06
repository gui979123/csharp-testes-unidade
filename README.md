# Introdução a Testes de Unidade em C#

Repositório com o exercício prático do bloco de **Introdução aos Testes de Unidade** da disciplina de POO com C#, seguindo o tutorial oficial da Microsoft:

https://learn.microsoft.com/pt-br/visualstudio/test/walkthrough-creating-and-running-unit-tests-for-managed-code

## Estrutura

| Projeto | Tipo | Descrição |
|---------|------|-----------|
| `BancoApp` | Biblioteca de Classes | Contém a classe `Conta` (regras de negócio) |
| `BancoApp.Tests` | MSTest Test Project | Contém os testes de unidade |

## Pré-requisitos

- [.NET SDK 6.0 ou superior](https://dotnet.microsoft.com/download)

## Como executar os testes

Na raiz do repositório:

```bash
dotnet test
```

Ou, dentro do Visual Studio:

1. Abra `BancoApp.sln`
2. Menu **Test** → **Run All Tests** (ou pressione `Ctrl+R, A`)

## Casos de teste implementados

- `Conta_DeveSerCriadaComTitularESaldoValidos`
- `Conta_DeveLancarExcecao_QuandoTitularVazio`
- `Conta_DeveLancarExcecao_QuandoSaldoNegativo`
- `Depositar_DeveAumentarSaldoCorretamente`
- `Depositar_DeveLancarExcecao_QuandoValorInvalido`
- `Sacar_DeveReduzirSaldoCorretamente`
- `Sacar_DeveLancarExcecao_QuandoSaldoInsuficiente`

## Autor

Guilherme - [@gui979123](https://github.com/gui979123)
