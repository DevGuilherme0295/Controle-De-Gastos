# 💰 Controle de Gastos

Aplicação de console em **C# (.NET)** desenvolvida em dupla para o projeto final da mentoria **Primeiros Commits** (Semana 4).

O programa permite registrar receitas e despesas categorizadas, acompanhar o saldo atual (receitas − despesas), consultar o total gasto por categoria e gerenciar os lançamentos (editar e remover) com validação completa de entradas.

![Tela do programa](image.png)

🔗 **Repositório:** [DevGuilherme0295/projeto-final-controle-de-gastos](https://github.com/DevGuilherme0295/projeto-final-controle-de-gastos)

---

## 🚀 Como rodar

**Pré-requisito:** ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado na máquina.

```bash
# 1. Clone o repositório
git clone https://github.com/DevGuilherme0295/projeto-final-controle-de-gastos.git

# 2. Entre na pasta do projeto
cd projeto-final-controle-de-gastos

# 3. Execute a aplicação
dotnet run
```

---

## ✨ Funcionalidades

O menu principal oferece 7 opções:

| Opção | Funcionalidade | Descrição |
|:---:|---|---|
| `[1]` | ➕ Novo lançamento | Cadastra receita ou despesa validando data (Enter vazio assume a data de hoje), descrição não vazia, tipo (1 = receita / 2 = despesa), categoria numerada (1 a 6) e valor maior que zero. |
| `[2]` | 📋 Listar lançamentos | Exibe todos os lançamentos em tabela alinhada por colunas (data sem hora, descrição, tipo, categoria e valor). |
| `[3]` | 💵 Saldo | Calcula e exibe o saldo atual (receitas − despesas), em 🟢 verde (positivo/zerado) ou 🔴 vermelho (negativo). |
| `[4]` | 📊 Gastos por categoria | Mostra o total gasto por categoria, ignorando receitas e exibindo apenas categorias com valor registrado. |
| `[5]` | ✏️ Editar lançamento | Escolhe um lançamento pelo número e altera data, descrição, tipo, categoria e valor. Enter vazio mantém o valor atual do campo. |
| `[6]` | 🗑️ Remover lançamento | Escolhe um lançamento pelo número (0 cancela), pede confirmação (s/n) e remove da carteira. |
| `[0]` | 🚪 Sair | Encerra o programa. |

### 🛡️ Validações

- **Valor:** `double.TryParse` e maior que zero (nada de texto ou valor negativo).
- **Data:** `DateTime.TryParse` no formato `dd/MM/aaaa`; Enter vazio vira a data de hoje no cadastro.
- **Opções e números da lista:** `int.TryParse` e dentro da faixa (1 até a quantidade de lançamentos).
- **Descrição:** não pode ficar vazia.

---

## 👥 Quem fez cada parte

**Dupla:**
- **Guilherme Machado** ([@DevGuilherme0295](https://github.com/DevGuilherme0295))
- **Tiago Leal Farias Rosa** ([@TiagoLealFarias](https://github.com/TiagoLealFarias))

### 🙋 Guilherme

| Parte | O que foi feito |
|---|---|
| 📁 Repositório | Criou o repositório, o projeto .NET, renomeou para `projeto-final-controle-de-gastos` e fez a divisão de tarefas |
| 📄 `Lancamento.cs` | Classe com descrição, valor, data, categoria, tipo e construtor |
| 📑 `Menu.cs` | Enum com as 7 opções do menu |
| 💼 `Carteira.cs` | Adicionar lançamento, listar, `Saldo()` (receitas − despesas) e a primeira versão do `SaldoPorCategoria()` |
| 🖥️ `Program.cs`: menu | Loop do menu, opção inválida, sair com 0, cabeçalho, cores e as funções auxiliares `Erro`, `Pausa` e `Sucesso` |
| 📝 `Program.cs`: cadastrar | Pede e valida todos os campos: data (Enter vazio = hoje), descrição não vazia, tipo 1/2, categoria de 1 a 6 e valor maior que zero |
| 📈 `Program.cs`: relatórios | Telas de listar (em colunas, data sem hora), saldo (verde/vermelho) e gastos por categoria (só as que têm valor) |
| ✏️ Editar lançamento | Método `EditarLancamento()` na `Carteira` e a tela de edição no `Program.cs`, com validação de cada campo e Enter para manter o valor atual |

### 🙋 Tiago

| Parte | O que foi feito |
|---|---|
| 🧮 Resumo por categoria | Corrigiu o `SaldoPorCategoria()` para ignorar receitas, assim "Salário" não aparece mais em "Gastos por categoria" |
| 🗑️ Remover lançamento | Método `RemoverLancamento()` na `Carteira` (valida o índice) e a tela de remoção no `Program.cs`, com lista numerada, opção 0 para cancelar, validação da faixa e confirmação s/n |
| 🔀 Integração | Revisou e fez o merge da branch de edição com a `main` (PR #3), resolvendo o encontro com a remoção |
| 📘 README | Escreveu o README do projeto e a imagem da tela |

### 🧾 Histórico de commits

| Data | Autor | Commit |
|---|---|---|
| 14/12 | Guilherme | Initial commit |
| 16/12 | Guilherme | Estrutura inicial: classes `Carteira`, `Lancamento` e enum `Menu` |
| 16/12 | Guilherme | Renomeia o projeto e adiciona a divisão de tarefas (`Carteira` e menu) |
| 17/12 | Guilherme | Cadastro de lançamento com validação de data, tipo e categoria |
| 17/12 | Guilherme | Melhora visual do terminal e aceita Enter como data de hoje |
| 17/12 | Tiago | Ignorando receita dos gastos (correção do resumo por categoria) |
| 17/12 | Guilherme | Início da edição + PR #1 |
| 17/12 | Tiago | Implementação da função de remoção de lançamento |
| 17/12 | Guilherme | Término do método de edição e do `Menu.Editar` + PR #2 |
| 17/12 | Tiago | Merge da `new-dev` na `main` (PR #3) |
| 18/12 | Tiago | Novo README |

### 🎯 Divisão de tarefas da reta final

| # | Tarefa | Arquivo(s) | Responsável |
|:---:|---|---|---|
| T1 | 🧮 Corrigir o resumo por categoria (impedir que receitas entrem em "Gastos por categoria") | `Carteira.cs` | Tiago |
| T2 | 🗑️ Remover lançamento (método na Carteira + tela no menu) | `Carteira.cs`, `Program.cs` | Tiago |
| T3 | 📘 README completo | `README.md` | Tiago |
| T4 | 🧪 Bateria de testes: tentar quebrar o programa | — | Tiago |
| G1 | ✏️ Editar lançamento (método na Carteira + tela no menu) | `Carteira.cs`, `Program.cs` | Guilherme |
| G2 | 🔍 Revisar e testar o que o Tiago subir; corrigir os bugs encontrados | Todos | Guilherme |
| D1 | 💬 Issues da revisão cruzada e respostas às Issues recebidas | GitHub | Os dois |

---

## 🧩 Dificuldades encontradas

- 📊 **Saldo por categoria:** separar as receitas (como "Salário") do resumo de gastos e manter o alinhamento entre índices e categorias. Resolvido pulando os lançamentos do tipo receita no laço.
- ✏️ **Edição:** estruturar a seleção por número e a troca segura das propriedades, tanto na `Carteira` quanto no menu. Resolvido carregando os valores atuais e deixando o Enter manter cada campo.
- 🗑️ **Remoção:** excluir por posição validando a faixa (1 até `Count`), lembrando do número − 1, com confirmação e sem quebrar a numeração da lista.
- 🔀 **Git em dupla:** juntar as branches de edição e remoção, que mexiam nos mesmos arquivos (`Carteira.cs` e `Program.cs`).

---

## 🤖 Uso de IA

A "interface" no terminal (cabeçalhos, bordas, cores, alinhamento de tabelas e mensagens auxiliares de erro/sucesso) foi construída com apoio de IA.
