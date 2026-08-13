Desafio em Squad – Sistema de Cadastro de Alunos

📚 Sobre o projeto

Este projeto foi desenvolvido como parte do Desafio em Squad – Sistema de Cadastro de Alunos.

O objetivo é desenvolver um sistema em C# capaz de cadastrar e consultar informações de alunos, utilizando os conceitos estudados até o momento no curso.

O desafio também tem como objetivo praticar:

Divisão de tarefas entre integrantes da squad;

Integração do código;

Boas práticas de programação;

Depuração.

🎯 Objetivo do sistema

O sistema deve permitir o cadastro de até 10 alunos.

Para cada aluno, devem ser armazenadas as seguintes informações:

Nome;

Idade;

Nota 1;

Nota 2.

As informações devem ser armazenadas utilizando arrays.

🧠 Conceitos utilizados

O projeto utiliza os seguintes conteúdos:

Variáveis;

Tipos de dados;

Operadores;

Estruturas condicionais;

Estruturas de repetição;

Arrays;

Boas práticas;

Depuração.

📋 Funcionalidades

Após os cadastros, o sistema apresenta um menu principal com as opções:

1 - Listar alunos
2 - Buscar aluno
3 - Exibir aprovados
4 - Exibir média da turma
0 - Encerrar

1 - Listar alunos

Exibe todos os alunos cadastrados, apresentando suas informações e a média.

Exemplo:

Nome: Ana
Idade: 20
Média: 8,5
-------------------------

2 - Buscar aluno

Permite pesquisar um aluno pelo nome.

Quando o aluno existe:

Aluno encontrado!
Nome: João
Idade: 19
Nota 1: 8
Nota 2: 9
Média: 8,5

Quando o aluno não existe:

Aluno não encontrado.

3 - Exibir aprovados

Exibe somente os alunos cuja média seja maior ou igual a 7.

Também informa a quantidade total de alunos aprovados.

Exemplo:

Alunos aprovados
Maria - Média 8,5
João - Média 7,2
Total: 2 alunos

4 - Exibir média da turma

Calcula e apresenta a média geral da turma considerando os alunos cadastrados.

0 - Encerrar

Encerra a execução do programa.

O menu deve utilizar uma estrutura de repetição para manter o programa funcionando até que o usuário escolha a opção de saída.

👥 Divisão da Squad

O desafio propõe a divisão das responsabilidades em cinco partes:

Integrante

Responsabilidade

Integrante 1

Cadastro

Integrante 2

Listagem

Integrante 3

Busca

Integrante 4

Aprovação

Integrante 5

Menu

Integrante 1 — Cadastro

Responsável por:

Criar os arrays;

Receber os dados dos alunos;

Armazenar as informações.

Integrante 2 — Listagem

Responsável por mostrar todos os alunos cadastrados.

Integrante 3 — Busca

Responsável por permitir a pesquisa de um aluno pelo nome e informar se ele foi encontrado.

Integrante 4 — Aprovação

Responsável por:

Mostrar alunos com média maior ou igual a 7;

Informar a quantidade de alunos aprovados.

Integrante 5 — Menu

Responsável por criar o menu principal utilizando uma estrutura de repetição, mantendo o programa em execução até o usuário escolher sair.

🛠️ Tecnologias

C#

.NET

Visual Studio Code / Visual Studio

Git

GitHub

▶️ Como executar

Clone o repositório.

Abra a pasta do projeto no Visual Studio Code ou Visual Studio.

Abra o terminal na pasta do projeto.

Execute o programa utilizando o .NET.

Exemplo:

dotnet run

📌 Regras principais

O sistema deve cadastrar no máximo 10 alunos.

Os dados dos alunos devem ser armazenados em arrays.

A média de cada aluno deve ser calculada a partir das duas notas.

Alunos com média maior ou igual a 7 são considerados aprovados.

O programa deve continuar funcionando até o usuário selecionar 0 - Encerrar.

📖 Referência do desafio

Este README foi elaborado com base no enunciado “Desafio em Squad – Sistema de cadastro de alunos”, que define o objetivo, os conteúdos, as regras, as funcionalidades e a divisão das responsabilidades da squad.