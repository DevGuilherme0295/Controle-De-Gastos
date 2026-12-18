💰 Controle de Gastos

Aplicação de console em C# (.NET) desenvolvida em dupla para o projeto final da mentoria Primeiros Commits (Semana 4).

O programa permite registrar receitas e despesas categorizadas, acompanhar o saldo atual (receitas - despesas), consultar o total gasto por categoria e gerenciar os lançamentos com validação completa de entradas.

![alt text](image.png)

🔗 Repositório: DevGuilherme0295/projeto-final-controle-de-gastos

🚀 Como rodar

Pré-requisito: ter o .NET SDK instalado na máquina.

# 1. Clone o repositório
git clone https://github.com/DevGuilherme0295/projeto-final-controle-de-gastos.git

# 2. Entre na pasta do projeto
cd projeto-final-controle-de-gastos

# 3. Execute a aplicação
dotnet run


✨ Funcionalidades

O menu principal oferece 7 opções:

Opção

Funcionalidade

Descrição

[1]

➕ Novo lançamento

Cadastra receita ou despesa validando data (Enter vazio assume a data de hoje), descrição não vazia, tipo (1 = receita / 2 = despesa), categoria numerada (1 a 6) e valor maior que zero.

[2]

📋 Listar lançamentos

Exibe todos os lançamentos em tabela alinhada por colunas (data sem hora, descrição, tipo, categoria e valor).

[3]

💵 Saldo

Calcula e exibe o saldo atual (receitas - despesas), colorido em 🟢 verde (positivo/zerado) ou 🔴 vermelho (negativo).

[4]

📊 Gastos por categoria

Mostra o total gasto por categoria (ignorando receitas e exibindo apenas categorias com valor registrado).

[5]

✏️ Editar lançamento

Permite selecionar um lançamento da lista e alterar seus dados.

[6]

🗑️ Remover lançamento

Permite selecionar um lançamento pelo número, confirmar a exclusão e removê-lo da carteira.

[0]

🚪 Sair

Encerra a programa.

👥 Quem fez cada parte

🏗️ 1. Base e estrutura inicial — Guilherme

Parte

O que foi feito

📁 Repositório

Criou o projeto, renomeou para projeto-final-controle-de-gastos e fez a estrutura inicial e a divisão de tarefas

📄 Lancamento.cs

Classe com descrição, valor, data, categoria, tipo e construtor

📑 Menu.cs

Enum com as 7 opções do menu

💼 Carteira.cs

Adicionar lançamento, listar, Saldo() (receitas − despesas) e primeira versão do SaldoPorCategoria()

🖥️ Program.cs: menu

Loop do menu, opção inválida, sair com 0, cabeçalho, cores e funções auxiliares Erro, Pausa e Sucesso

📝 Program.cs: cadastrar

Pede e valida todos os campos: data (Enter vazio = hoje, recusa data inválida), descrição não vazia, tipo 1/2, categoria numerada de 1 a 6, valor maior que zero e sem texto

📈 Program.cs: relatórios

Telas de listar (em colunas, data sem hora), saldo (verde/vermelho) e gastos por categoria (só as que têm valor)

🎯 2. Divisão de tarefas da reta final (a partir da T1)

#

Tarefa

Arquivo(s)

Responsável

T1

🧮 Corrigir o resumo por categoria (impedir que receitas como "Salário" entrem em "Gastos por categoria")

Carteira.cs

Tiago

T2

🗑️ Remover lançamento (método na Carteira + tela no menu)

Carteira.cs, Program.cs

Tiago

T3

📘 README completo

README.md

Tiago

T4

🧪 Bateria de testes: tentar quebrar o programa

—

Tiago

G1

✏️ Editar lançamento (método na Carteira + tela no menu)

Carteira.cs, Program.cs

Guilherme

G2

🔍 Revisar e testar o que o Tiago subir; corrigir os bugs encontrados

Todos

Guilherme

D1

💬 Issues da revisão cruzada e respostas às Issues recebidas

GitHub

Os dois

🧩 Dificuldades encontradas

Durante o desenvolvimento, os principais desafios foram:

📊 Método de saldo por categoria: dificuldade em separar corretamente as receitas (como "Salário") do resumo de gastos por categoria e manter o alinhamento entre índices e categorias.

✏️ Método de edição: dificuldade em estruturar a seleção por índice e a atualização segura das propriedades do lançamento tanto na Carteira quanto no menu.

🗑️ Método de remoção: dificuldade em implementar a exclusão por posição com validação de faixa (1 até Count) e confirmação sem quebrar a numeração da lista.

🤖 Uso de IA

A "interface" no terminal (cabeçalhos, bordas, cores, alinhamento de tabelas e mensagens auxiliares de erro/sucesso) foi construída com apoio de IA.

📌 Commit sugerido

git add README.md
git commit -m "Escreve README do projeto"
git push
