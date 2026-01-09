# Sistema de Gerenciamento de Biblioteca

![Badge em Desenvolvimento](http://img.shields.io/static/v1?label=STATUS&message=EM%20DESENVOLVIMENTO&color=GREEN&style=for-the-badge)
![Badge C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Badge .NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

## Sobre o projeto

Um sistema de console focado em aplicar os pilares de **Programção Orientada a Objetos**.
O objetivo é'simular o dia a dia de uma biblioteca, onde diferentes tipos de pessoas (Alunos, Funcionários) possuem regras de negócio distintas para emprestimo de livros.

O projeto foi desenvolvido para treinar conceitos avançados de C# e arquitetura limpa.

## Funcionalidades e Conceitos Aplicados

Este não é apenas um CRUD simples. O projeto foca em:

- **Abstração:** Uso de classes base (`Pessoa`) para moldar comportamentos.
- **Herança:** Criação de `Aluno` e `Funcionario` herdando características comuns.
- **Polimorfismo:** Método `LimiteDeEmprestimo()` se comporta diferente para cada cargo (Override).
- **Encapsulamento:** Uso de propriedades com `private set` e geração automática de IDs (`Guid`).
- **Listas Genéricas:** Manipulação de coleções (`List<T>`) para gerenciar o banco de dados em memória.

## Como Executar

1. Clone o projeto:
```bash
git clone [https://github.com/Misavski2/Biblioteca.git]

2. Entre na pasta:
cd nome-do-projeto

3. Execute via terminal:
dotnet run