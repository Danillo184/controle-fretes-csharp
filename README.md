# Controle de Fretes — Console em C#/.NET

Sistema de console desenvolvido em **C# com .NET** para registrar valores de fretes logísticos e acompanhar o total em relação a um orçamento de **R$ 1.000,00**.

> **Versão atual: v1.0 — versão pura**
>
> Esta é a primeira versão do projeto, publicada com o código em sua forma inicial e o fluxo principal funcionando. Ela ainda não possui blindagem contra erros de digitação e entradas inválidas. Essa evolução será publicada depois como **v1.1**, no mesmo repositório, para deixar clara a evolução do mesmo código.

## O que o sistema faz

- Registra o valor de um frete por vez.
- Guarda os valores registrados durante a execução do programa.
- Exibe um extrato com cada frete registrado.
- Soma todos os valores e mostra o total formatado com duas casas decimais.
- Avisa se o total ficou **dentro do orçamento** de R$ 1.000,00 ou se o **orçamento foi ultrapassado**.
- Mantém um menu principal em funcionamento até o usuário escolher sair.

## Menu

```text
== MENU ==
[1] Registrar
[2] Relatorio
[3] sair
```

### 1 — Registrar

O sistema pede o valor do frete, adiciona esse valor à lista de registros e confirma com a mensagem `REGISTRADO`. Depois, volta para o menu principal.

### 2 — Relatório

O sistema exibe o extrato com os valores registrados, soma todos eles e compara o total com o orçamento de R$ 1.000,00:

- Total até R$ 1.000,00: **Dentro do ORÇAMENTO**
- Total acima de R$ 1.000,00: **ORÇAMENTO ULTRAPASSADO**

### 3 — Sair

Encerra o programa.

## Conceitos praticados

- Métodos estáticos para separar as operações de registro e relatório.
- Lista (`List<double>`) para armazenar os valores dos fretes.
- Passagem da lista por referência para os métodos do sistema.
- Laço `while` para manter o menu ativo.
- Estrutura `switch` para escolher a operação.
- Laço `foreach` para percorrer os registros e calcular o total.
- Condicional `if` / `else` para verificar o orçamento.
- Formatação do total com duas casas decimais.

## Como executar

Pré-requisito: SDK do .NET instalado.

```bash
dotnet run
```

## Relatório da versão v1.0

Nesta etapa, o objetivo foi construir a base do sistema: registrar valores de fretes, gerar o extrato e verificar automaticamente se o total respeita o orçamento de R$ 1.000,00. O código foi publicado como **versão pura** justamente para registrar o ponto de partida do projeto.

### Limitações conhecidas da v1.0

Como esta versão ainda não foi blindada, entradas inválidas podem interromper a execução. Exemplos:

- Digitar texto ou deixar o campo vazio onde o sistema espera um número.
- Informar valor zero ou negativo, que ainda é aceito pelo registro.
- Informar valores em formato inesperado.

Outras limitações desta versão:

- Os registros ficam apenas na memória: ao fechar o programa, os valores são apagados.
- Cada frete é guardado somente pelo valor, sem data, origem, destino ou cliente.
- O orçamento de R$ 1.000,00 é fixo no código e vale para a soma acumulada enquanto o programa estiver aberto.
- Não há edição, exclusão ou busca de registros.

### Próxima evolução — v1.1 (blindagem)

A próxima versão deve tratar entradas inválidas sem fechar o programa, recusar valores zerados ou negativos e deixar o sistema mais seguro para uso contínuo. Cada melhoria será registrada no [CHANGELOG](CHANGELOG.md).
