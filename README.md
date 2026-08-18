# Korp ERP - Sistema de Emissão de Notas Fiscais

Este é um projeto técnico desenvolvido para demonstrar a criação de um sistema de emissão de notas fiscais utilizando uma arquitetura de microsserviços e um frontend moderno.

## 🚀 Tecnologias Utilizadas

**Frontend:**
* **Angular:** Framework para a construção da interface de usuário.
* **Angular Material:** Biblioteca de componentes de UI.
* **RxJS:** Para programação reativa e requisições HTTP.

**Backend (Microsserviços):**
* **C# (.NET 9):** Linguagem e framework para a construção das APIs.
* **Entity Framework Core:** ORM (Object-Relational Mapper) para manipulação do banco de dados.
* **SQLite:** Banco de dados leve para o ambiente de desenvolvimento.

## 🏗️ Arquitetura e Comunicação

O sistema foi estruturado em três componentes que se comunicam através de URLs fixas (`hardcoded`).

1.  **Frontend (Angular)**
    *   Roda em `http://localhost:4200`.
    *   É a interface do usuário para cadastrar produtos e emitir notas.
    *   Chama a `InventoryAPI` na porta `5197`.
    *   Chama a `BillingAPI` na porta `5182`.

2.  **InventoryAPI (Estoque)**
    *   Roda em `http://localhost:5197`.
    *   Microsserviço responsável por gerenciar os produtos (criar, ler, atualizar, deletar).
    *   Expõe um endpoint para abater o saldo do estoque.

3.  **BillingAPI (Faturamento)**
    *   Roda em `http://localhost:5182`.
    *   Microsserviço que gerencia a criação das notas fiscais.
    *   Para abater o estoque, ele se comunica com a `InventoryAPI` (chamando `http://localhost:5197`).

> ⚠️ **Importante:** As URLs de comunicação estão fixas dentro do código-fonte. Para alterar as portas, é necessário editar os arquivos de serviço do Angular (`*.ts`) e o `NotasFiscaisController.cs` da `BillingAPI`.

## ⚙️ Como Executar o Projeto

Siga os passos abaixo na ordem correta para rodar o projeto localmente.

### Pré-requisitos
* [Node.js](https://nodejs.org/) (recomendado LTS)
* [Angular CLI](https://angular.dev/tools/cli) (`npm install -g @angular/cli`)
* [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

### 1. Backend: Preparando e Rodando os Microsserviços

É essencial que as APIs de backend estejam rodando antes de iniciar o frontend.

**A. Preparando os Bancos de Dados (Primeira vez):**
1.  Abra um terminal e navegue até a pasta `InventoryAPI`. Execute:
    ```bash
    dotnet ef database update
    ```
2.  Navegue até a pasta `BillingAPI`. Execute:
    ```bash
    dotnet ef database update
    ```
    *(Estes comandos usarão o Entity Framework para criar os arquivos `inventory.db` e `billing.db` com as tabelas necessárias).*

**B. Iniciando as APIs:**
1.  **Iniciando a InventoryAPI (Estoque):**
    *   Em um terminal na pasta `InventoryAPI`, execute:
        ```bash
        dotnet run
        ```
    *   A API iniciará em **`http://localhost:5197`**.

2.  **Iniciando a BillingAPI (Faturamento):**
    *   Abra um **novo** terminal na pasta `BillingAPI` e execute:
        ```bash
        dotnet run
        ```
    *   A API iniciará em **`http://localhost:5182`**.

Deixe os dois terminais das APIs abertos e rodando.

### 2. Frontend: Rodando a Aplicação Angular

1.  Abra um **terceiro** terminal e navegue até a pasta `frontend`.
2.  Instale as dependências:
    ```bash
    npm install
    ```
3.  Inicie a aplicação:
    ```bash
    ng serve -o
    ```
    *(A aplicação abrirá automaticamente no navegador em `http://localhost:4200`)*.

## Endpoints das APIs

Abaixo estão os principais endpoints expostos pelos microsserviços.

### InventoryAPI (`http://localhost:5197`)
| Método | Rota                         | Descrição                                         |
|--------|------------------------------|---------------------------------------------------|
| `GET`    | `/api/produtos`              | Retorna a lista de todos os produtos.             |
| `GET`    | `/api/produtos/{id}`         | Busca um produto específico pelo seu ID.          |
| `POST`   | `/api/produtos`              | Cadastra um novo produto.                         |
| `DELETE` | `/api/produtos/{id}`         | Deleta um produto.                                |
| `POST`   | `/api/produtos/{id}/abater-estoque` | **(Uso interno pela BillingAPI)** Subtrai uma quantidade do saldo do produto. |

### BillingAPI (`http://localhost:5182`)
| Método | Rota                | Descrição                                         |
|--------|---------------------|---------------------------------------------------|
| `GET`    | `/api/notafiscal`     | Retorna a lista de todas as notas fiscais.      |
| `GET`    | `/api/notafiscal/{id}`| Busca uma nota fiscal específica pelo seu ID.   |
| `POST`   | `/api/notafiscal`     | Cria uma nota, acionando o abatimento de estoque na `InventoryAPI`. |
| `DELETE` | `/api/notafiscal/{id}`| Deleta uma nota fiscal.                           |

## 🧪 Como Testar as Funcionalidades

1.  **Cadastro de Produto:** Acesse a aba "Produtos", informe a descrição e o saldo inicial, e clique em "Cadastrar Produto". O item deve aparecer imediatamente na tabela "Estoque Atual".
2.  **Emissão de Nota Fiscal:** Vá para a aba "Notas Fiscais". Adicione itens à nota (verifique se os produtos cadastrados estão disponíveis no select).
3.  **Abatimento de Estoque:** Clique em "Emitir Nota e Imprimir". O sistema mostrará um indicador de carregamento.
4.  **Validação:** Após o sucesso, volte à aba "Produtos" e confirme se o saldo do produto escolhido foi corretamente subtraído com base na quantidade informada na nota.
5.  **Tratamento de Falhas:** Desligue temporariamente o terminal da `InventoryAPI` (Estoque). Tente emitir uma nota fiscal. O sistema não deve quebrar e sim exibir a mensagem: *"O Serviço de Estoque está temporariamente indisponível. Não foi possível imprimir a nota."*

## 👨‍💻 Autor

**Carlos Alberto**
* [LinkedIn](https://www.linkedin.com/in/carlos-alberto-br/)
* [GitHub](https://github.com/carlos-albertoo)
* Email: carliinhos1994@gmail.com
---
*Projeto desenvolvido como teste técnico para a Korp.*