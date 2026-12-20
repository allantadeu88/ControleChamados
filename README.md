# ControleChamados

## Sobre o projeto

Sistema de controle de chamados técnicos de campo, desenvolvido em C#, com o objetivo de facilitar o gerenciamento dos atendimentos técnicos e o acompanhamento dos prazos de SLA.

O projeto foi desenvolvido com base em situações reais da rotina de um técnico de campo.

## Funcionalidades

- Cadastro de chamados técnicos.
- Numeração automática dos chamados.
- Listagem geral de chamados.
- Listagem de chamados em aberto.
- Alteração de status dos chamados.
- Encerramento de chamados pelo número.
- Resumo gerencial dos atendimentos.
- Armazenamento e recuperação de dados em JSON.
- Pesquisa de chamados por cliente.
- Pesquisa de chamados por status.
- Ordenação de chamados por urgência do SLA.
- Identificação de chamados com SLA vencido.

## Status dos chamados

- Aberto.
- Deslocamento.
- Atendimento.
- Fechado.

## Tecnologias utilizadas

- C#
- .NET 10
- Programação Orientada a Objetos (POO)
- JSON
- LINQ
- Visual Studio 2022
- Git e GitHub

## Estrutura do projeto

- Program.cs: execução e demonstração das funcionalidades.
- Chamado.cs: propriedades e comportamentos dos chamados.
- GerenciadorChamados.cs: gerenciamento, consultas e relatórios.
- StatusChamado.cs: definição dos status disponíveis.
- ArquivoJson.cs: armazenamento e recuperação dos dados.

## Como executar

1. Clone ou baixe o repositório.
2. Abra o arquivo ControleChamados.slnx no Visual Studio.
3. Execute o projeto.

Também é possível executar pelo terminal, na pasta raiz do repositório:

    dotnet run --project ControleChamados

Na primeira execução, o sistema cadastra chamados de exemplo e cria automaticamente o arquivo chamados.json.

Nas próximas execuções, os dados armazenados são recuperados.

Atualmente, as funcionalidades são demonstradas pelo console, utilizando chamados de exemplo definidos no código.

## Melhorias futuras

- Implementação de banco de dados.
- Identificação de equipamentos por patrimônio ou número de série.
- Identificação automática do cliente vinculado ao equipamento.
- Inclusão de novos status, como aguardando peças.
- Personalização do SLA conforme o contrato do cliente.
- Melhor organização das responsabilidades entre as classes.
- Tratamento de exceções na leitura de arquivos JSON.
- Implementação de menu interativo.
- Desenvolvimento de uma API.

## Autor

Allan Tadeu dos Santos

```bash
dotnet run --project ControleChamados
```

## Situação do projeto

Em desenvolvimento.
