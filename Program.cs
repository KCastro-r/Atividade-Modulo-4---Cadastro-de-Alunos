/*Desafio em Squad – Sistema de cadastro
de alunos
Objetivo
Sua squad deverá desenvolver um sistema em C# que permita cadastrar e consultar
informações de alunos utilizando apenas os conceitos estudados até o momento.
Durante o desenvolvimento, pratiquem a divisão de tarefas, integração do código e boas
práticas de programação.
Conteúdos utilizados
● Variáveis
● Tipos de dados
● Operadores
● Estruturas condicionais
● Estruturas de repetição
● Arrays
● Boas práticas
● Depuração
Regras
O sistema deverá permitir cadastrar até 10 alunos.
Para cada aluno deverão ser armazenados:
● Nome
● Idade
● Nota 1
● Nota 2
Essas informações deverão ser armazenadas em arrays.
Após os cadastros, o sistema deverá apresentar um menu com as seguintes opções:
None
None
1 - Listar alunos
2 - Buscar aluno
3 - Exibir aprovados
4 - Exibir média da turma
0 - Encerrar
Divisão da Squad
Integrante 1 — Cadastro
Responsável por:
● Criar os arrays.
● Receber os dados dos alunos.
● Armazenar as informações.
Integrante 2 — Listagem
Responsável por mostrar todos os alunos cadastrados.
Exemplo:
Nome: Ana
Idade: 20
Média: 8,5
-------------------------
None
None
None
Integrante 3 — Busca
Permitir pesquisar um aluno pelo nome.
Caso exista:
Aluno encontrado!
Nome: João
Idade: 19
Nota 1: 8
Nota 2: 9
Média: 8,5
Caso não exista:
Aluno não encontrado.
Integrante 4 — Aprovação
Mostrar apenas os alunos cuja média seja maior ou igual a 7.
Também informar quantos alunos foram aprovados.
Exemplo:
Alunos aprovados
Maria - Média 8,5
João - Média 7,2
Total: 2 alunos
Integrante 5 — Menu
Criar o menu principal utilizando uma estrutura de repetição para que o programa continue
funcionando até o usuário escolher sair*/

Console.WriteLine("---------DESAFIO EM SQUAD – SISTEMA DE CADASTRO---------");
//Integrante 1 — Cadastro
string[] nomes = new string[10];
int[] idade = new int[10];
double[] nota1 = new double[10];
double[] nota2 = new double[10];
double[] mediaAlunos = new double[10];
double somaMedia = 0;
double mediaTurma;

for (int i = 0; i <= 9; i++)
{

    Console.Clear();

    Console.WriteLine("---------- CADASTRO ALUNOS ---------");
    Console.WriteLine($"Digite o nome do {i + 1}º aluno:");
    string? nomeDigitado = Console.ReadLine();
    nomeDigitado = nomeDigitado?.Replace(" ","");
    // Caso meu usuário digite espaço e ter entender não irá aceitar. COmo entrada válida.
    while (nomeDigitado == "" || nomeDigitado == null)
    {
        Console.WriteLine("Nome Inválido. Digite o nome do aluno novamente:");
        nomeDigitado = Console.ReadLine();
    }
    
    bool nomeExiste;

    do
    {
        nomeExiste = false;
        //Uso j < i porque i representa o aluno que estou cadastrando, e j percorre apenas os alunos anteriores para verificar se o nome já foi cadastrado.
        for (int j = 0; j < i; j++)
        {
            //Trim() remove espaços no início/fim, ToLower() ignora maiúsculas/minúsculas e Replace(" ", "") remove os espaços entre as palavras, facilitando a comparação dos nomes.
            if (nomes[j].Trim().ToLower().Replace(" ", "") == nomeDigitado?.Trim().ToLower().Replace(" ", ""))
            {
                nomeExiste = true;
                break;
            }
        }

        if (nomeExiste==true)
        {
            Console.WriteLine("Esse nome já foi cadastrado.");
            Console.WriteLine("Digite outro nome:");
            nomeDigitado = Console.ReadLine();
            nomeDigitado = nomeDigitado?.Replace(" ","");
            // Caso meu usuário digite espaço e ter entender não irá aceitar. COmo entrada válida.
            while (nomeDigitado == "" || nomeDigitado == null)
            {
                Console.WriteLine("Nome Inválido. Digite o nome do aluno novamente:");
                nomeDigitado = Console.ReadLine();
            //While fazendo a tratativa caso meu usuário digite null ou espaço vazio
            }
        }

    } while (nomeExiste==true);

    if (nomeDigitado!=null)
    {
        nomes[i] = nomeDigitado; 
    }
    
    Console.WriteLine($"Digite a idade do {i + 1}º aluno:");
    while (!int.TryParse(Console.ReadLine(), out idade[i]))
    {
        Console.WriteLine("Informação Inválida. Digite a idade do aluno novamente:");
    }
    //“O ! significa NÃO: enquanto NÃO conseguir transformar o que foi digitado em número inteiro, peça novamente.”

    Console.WriteLine($"Digite a primeira nota do {i + 1}º aluno:");
    while (!double.TryParse(Console.ReadLine(), out nota1[i]))
    {
        Console.WriteLine("Informação Inválida. Digite a primeira nota novamente:");
    }

    Console.WriteLine($"Digite a segunda nota do {i + 1}º aluno:");
    while (!double.TryParse(Console.ReadLine(), out nota2[i]))
    {
        Console.WriteLine("Informação Inválida. Digite a segunda nota novamente:");
    }
}

for (int i = 0; i <= 9; i++)
{
    mediaAlunos[i] = (nota1[i] + nota2[i]) / 2;
    somaMedia = somaMedia + mediaAlunos[i];
}
mediaTurma = somaMedia / 10;


int opcao;

do
{
    //Integrante 5 — Menu
    Console.WriteLine("========= MENU =========");
    Console.WriteLine("1 - Listar alunos");
    Console.WriteLine("2 - Buscar aluno");
    Console.WriteLine("3 - Exibir aprovados");
    Console.WriteLine("4 - Exibir média da turma");
    Console.WriteLine("0 - Encerrar");
    Console.WriteLine("Escolha uma opção: ");
    while (!int.TryParse(Console.ReadLine(), out opcao))
    {
        Console.WriteLine("Opção Inválida. Digite a opção 1 - Listar; 2 - Buscar; 3 - Aprovados; 4 - Média ou 0 - Sair :");
    }
    switch (opcao)
    {
        //Integrante 2 — Listagem
        case 1:
            {
                for (int i = 0; i <= 9; i++)
                {
                    Console.WriteLine($"Nome: {nomes[i]} | Idade: {idade[i]} | Média: {mediaAlunos[i]}");
                }
                Console.ReadKey();
                //“Uso Console.ReadKey() para pausar o programa e permitir que o usuário veja o resultado antes de voltar ao menu.”
                break;
            }
        //Integrante 3 — Busca
        case 2:
            {
                Console.WriteLine($"Digite o nome do Aluno que deseja encontrar:");
                string? nomePesquisa = Console.ReadLine();

                bool encontrado = false;
                int posicao = -1;
                for (int i = 0; i < nomes.Length; i++)
                {
                    if (nomes[i].Trim().ToLower().Replace(" ", "") == nomePesquisa?.Trim().ToLower().Replace(" ", ""))
                    {
                        encontrado = true;
                        posicao = i;
                        break;
                    }
                }
                if (encontrado == true)
                {
                    Console.WriteLine($"Nome: {nomes[posicao]} | Idade: {idade[posicao]} | Nota 1:{nota1[posicao]} | Nota 2: {nota2[posicao]} |  Média: {mediaAlunos[posicao]}");
                }
                else
                {
                    Console.WriteLine("Aluno não encontrado.");
                }
                Console.ReadKey();
                break;
            }
        //Integrante 4 — Aprovação
        case 3:
            {
                int contagemAprovados = 0;
                for (int i = 0; i <= 9; i++)
                {
                    if (mediaAlunos[i] >= 7)
                    {
                        Console.WriteLine($"Nome: {nomes[i]} | Média: {mediaAlunos[i]}");
                        contagemAprovados = contagemAprovados + 1;
                    }
                }
                Console.WriteLine($"Total Aprovados:{contagemAprovados}");
                Console.ReadKey();
                break;
            }
        //Integrante 4 — Aprovação
        case 4:
            {
                Console.WriteLine($"A média da turma é: {mediaTurma}");
                Console.ReadKey();
                break;
            }
        case 0:
            {
                if (opcao == 0)
                {
                    Console.Clear();
                    Console.WriteLine("Sistema encerrado. Obrigado!");
                }
                break;
            }
       // Tratativa de excessão. Se o usuário digitar alguma opção diferente da opção do Menu. 
        default: 
            Console.WriteLine("Opção Inválida. As opções são 1 - Listar; 2 - Buscar; 3 - Aprovados; 4 - Média ou 0 - Sair."); 
        break;
    }
}
while (opcao != 0);
