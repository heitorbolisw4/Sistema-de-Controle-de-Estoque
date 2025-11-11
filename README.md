# Sistema de Controle de Estoque (Windows Forms)

[cite_start]Este projeto é uma atividade acadêmica desenvolvida para a disciplina de **Lógica de Programação e Algoritmos II** [cite: 4][cite_start], do curso de Ciência da Computação da Unitri[cite: 1, 3].

[cite_start]O objetivo é criar um aplicativo introdutório utilizando C# e Windows Forms (.NET Framework) [cite: 8] [cite_start]para gerenciar o cadastro de produtos, exibi-los em uma lista (`ListView`) e salvar os dados em um arquivo local (CSV ou TXT)[cite: 8]. [cite_start]O projeto também implementa o tratamento básico de exceções[cite: 8, 69].

## 🛠️ Tecnologias Utilizadas

* [cite_start]**Plataforma:** Windows Forms, .NET Framework 4.8 [cite: 10]
* [cite_start]**Linguagem:** C# [cite: 11]
* [cite_start]**Controles principais:** `Form`, `ListView`, `TextBox`, `Button`, `MessageBox` [cite: 12]

## 🎯 Funcionalidades Obrigatórias

[cite_start]O sistema cumpre os seguintes requisitos obrigatórios da atividade[cite: 49]:

* [cite_start]**Cadastro de Produto:** Permite inserir os dados de um produto (Código, Descrição, Fornecedor, Preço, Quantidade) [cite: 42] [cite_start]e salvá-lo em uma lista em memória[cite: 51].
* [cite_start]**Validação de Cadastro:** O campo **Código** não pode estar vazio e não pode ser duplicado (validação antes da inserção)[cite: 52].
* [cite_start]**Listagem em Grade:** Após cada cadastro, o `ListView` é atualizado para exibir todos os produtos registrados [cite: 53][cite_start], com colunas para todos os atributos[cite: 43, 44].
* [cite_start]**Persistência de Dados:** Salva o conteúdo atual da lista de produtos em um arquivo (CSV ou TXT, usando `;` como separador), sobrescrevendo o arquivo anterior[cite: 54, 56, 57].
* [cite_start]**Botão Novo:** Limpa os campos de texto do formulário para permitir a inserção de um novo item[cite: 45].
* [cite_start]**Tratamento de Exceções:** Utiliza `try/catch` para proteger operações críticas, como o salvamento de arquivo [cite: 78] [cite_start]e a conversão de campos numéricos (Preço, Quantidade) [cite: 79][cite_start], exibindo um `MessageBox` em caso de erro[cite: 75].

## 🗂️ Estrutura do Projeto

[cite_start]Conforme solicitado na atividade, o projeto está estruturado em arquivos de classe separados[cite: 187]:

* [cite_start]**`Produto.cs`:** Classe de entidade que representa um produto[cite: 16, 91]. [cite_start]Contém os atributos (código, descrição, fornecedor, preço, quantidade) [cite: 21-26][cite_start], um construtor parametrizado [cite: 27, 93] [cite_start]e propriedades encapsuladas[cite: 28, 101].
* [cite_start]**`Estoque.cs`:** Classe responsável por gerenciar a coleção de produtos (`List<Produto>`)[cite: 18, 32, 104]. [cite_start]Inclui métodos para as operações de gerenciamento [cite: 35][cite_start], como `AdicionarProduto`[cite: 106].
* [cite_start]**`MainForm.cs`:** O formulário principal da aplicação (UI) [cite: 19][cite_start], responsável por controlar as interações do usuário e os eventos dos botões (como `btnSalvar_Click` e `btnNovo_Click`)[cite: 124, 132, 134].

## ▶️ Como Executar

- Pré‑requisitos: Windows, .NET Framework 4.8 e Visual Studio 2019/2022 (ou superior).
- Abra o arquivo de solução `.sln` no Visual Studio.
- Defina a configuração `Debug` (ou `Release`) e pressione `F5` para executar.
- Alternativa: após compilar, execute o `*.exe` em `bin/Debug/` ou `bin/Release/` do projeto Windows Forms.

## ⚙️ Compilar via Linha de Comando

- Abra o "Developer Command Prompt for VS".
- No diretório da solução, rode:
  - `msbuild /t:Build /p:Configuration=Release`
- Saída esperada: executável em `bin/Release/` dentro do projeto Windows Forms.

## 📸 Screenshot

Abaixo um exemplo da tela principal. Para manter o repositório organizado, salve as imagens em `docs/`.

![Tela Principal](docs/screenshot-form.png)
