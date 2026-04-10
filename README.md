# Korp ERP - Sistema de Emissão de Notas Fiscais

Este é um projeto técnico desenvolvido para demonstrar a criação de um sistema de emissão de notas fiscais utilizando uma arquitetura de microsserviços e um frontend moderno.

## 🚀 Tecnologias Utilizadas

**Frontend:**
* **Angular:** Framework para a construção da interface de usuário.
* **Angular Material:** Biblioteca de componentes de UI para um visual moderno e responsivo.
* **RxJS:** Para o gerenciamento de estados assíncronos e requisições HTTP (Observables).

**Backend (Microsserviços):**
* **C# (.NET 8):** Linguagem e framework para a construção das APIs.
* **Entity Framework Core:** ORM (Object-Relational Mapper) para manipulação do banco de dados.
* **SQLite:** Banco de dados leve e prático para o ambiente de desenvolvimento.

## 🏗️ Arquitetura

O sistema foi estruturado em três partes principais:

1.  **Frontend (Angular):** Interface onde o usuário interage, permitindo cadastrar produtos, emitir notas e visualizar o estoque.
2.  **InventoryAPI (Estoque):** Microsserviço responsável por gerenciar os produtos e seus saldos.
3.  **BillingAPI (Faturamento):** Microsserviço responsável pela criação e emissão das notas fiscais, comunicando-se com a `InventoryAPI` para abater o estoque.

## ⚙️ Como Executar o Projeto

Siga os passos abaixo para rodar o projeto localmente:

### Pré-requisitos
* [Node.js](https://nodejs.org/) (recomendado LTS)
* [Angular CLI](https://angular.dev/tools/cli) (`npm install -g @angular/cli`)
* [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)

### 1. Rodando os Microsserviços (Backend)

O projeto utiliza o banco de dados **SQLite**, então as tabelas serão criadas automaticamente nos arquivos `.db`.

**Iniciando a InventoryAPI (Estoque):**
1.  Abra um terminal e navegue até a pasta `InventoryAPI`.
2.  Execute o comando:
    ```bash
    dotnet run
    ```
    *(Verifique no console em qual porta a API iniciou, ex: http://localhost:5197)*

**Iniciando a BillingAPI (Faturamento):**
1.  Abra um novo terminal e navegue até a pasta `BillingAPI`.
2.  Execute o comando:
    ```bash
    dotnet run
    ```
    *(Verifique no console em qual porta a API iniciou, ex: http://localhost:5001)*

> ⚠️ **Atenção:** Certifique-se de que a `BillingAPI` esteja configurada (no `Program.cs` ou no controlador) para se comunicar com a porta correta da `InventoryAPI`.

### 2. Rodando o Frontend (Angular)

1.  Abra um terceiro terminal e navegue até a pasta `frontend`.
2.  Instale as dependências:
    ```bash
    npm install
    ```
3.  Inicie a aplicação:
    ```bash
    ng serve -o
    ```
    *(A aplicação abrirá automaticamente no navegador em `http://localhost:4200`)*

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