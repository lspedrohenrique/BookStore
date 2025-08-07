# Desafio Prático: API de Livraria com ASP.NET Core

## Sobre o Projeto

Este repositório contém o desenvolvimento de uma API RESTful para uma livraria online, criada como um desafio de conclusão de um módulo de estudos sobre APIs na plataforma .NET com C#. O principal objetivo do projeto foi aplicar e solidificar os conhecimentos na construção de endpoints para operações de CRUD (Criar, Ler, Atualizar e Excluir), seguindo as melhores práticas do mercado.

O sistema permite gerenciar o acervo de uma livraria, incluindo a criação, visualização, edição e exclusão de livros.

## Tecnologias Utilizadas

* **Linguagem:** C#
* **Framework:** ASP.NET Core
* **Plataforma:** .NET
* **Documentação da API:** Swagger (OpenAPI)
* **IDE:** Visual Studio

## Arquitetura e Funcionalidades

O projeto foi estruturado utilizando uma arquitetura em camadas para garantir a **separação de responsabilidades (Separation of Concerns)**, facilitando a manutenção e a escalabilidade da aplicação.

* **Controllers:** Responsáveis por receber as requisições HTTP, validar os dados de entrada e retornar as respostas adequadas.
* **Services:** Camada que contém toda a lógica de negócio da aplicação, desacoplando o controller das regras de manipulação dos dados.
* **DTOs (Data Transfer Objects):** Utilizados para modelar os dados que trafegam entre o cliente e a API, permitindo validações robustas com *Data Annotations* e protegendo o modelo de domínio interno.
* **Entities:** Classes que representam as entidades do domínio da aplicação (neste caso, o `Book`).
* **Data:** Camada de acesso a dados, simulada com um banco de dados em memória para fins de desenvolvimento.

### Endpoints da API

A API expõe os seguintes endpoints para gerenciamento de livros:

| Verbo HTTP | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/books` | Retorna uma lista com todos os livros. |
| `GET` | `/api/books/{id}` | Busca e retorna um livro específico pelo seu ID. |
| `POST` | `/api/books` | Cria um novo livro no acervo. |
| `PUT` | `/api/books/{id}` | Atualiza todas as informações de um livro existente. |
| `DELETE` | `/api/books/{id}` | Exclui um livro do acervo. |
| `GET` | `/api/books/genres` | (Endpoint bônus) Retorna uma lista com todos os gêneros de livros disponíveis. |

### Principais Conceitos e Boas Práticas Aplicadas

* **Princípios REST:** Utilização correta dos verbos HTTP e dos status codes para cada operação.
* **Validação de Dados:** Uso de *Data Annotations* nos DTOs (`[Required]`, `[StringLength]`, `[Range]`) para garantir a integridade dos dados recebidos.
* **Herança de Controllers:** Criação de um `BookStoreBaseController` para evitar a repetição de código (`DRY - Don't Repeat Yourself`).
* **Documentação com Swagger:** Implementação do Swagger para gerar uma documentação interativa e clara da API, com o auxílio do atributo `[ProducesResponseType]`.
* **Uso de `enum`:** Utilização de um `enum` (`BookGenre`) para representar os gêneros dos livros, tornando o código mais legível e seguro contra erros de digitação.
* **Banco de Dados em Memória:** Simulação de um banco de dados para focar na lógica da API sem a necessidade de uma infraestrutura externa.

## Autor

* **Pedro Henrique**
* **GitHub:** [@lspedrohenrique](https://github.com/lspedrohenrique)

## Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.
