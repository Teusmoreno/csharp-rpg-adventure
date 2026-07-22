// C# RPG Adventure
// Capítulo 1: Criação de Personagem

// Conceitos praticados:
// - Console.WriteLine para exibir mensagens
// - Console.ReadLine para receber informações do jogador
// - Variáveis para armazenar dados
// - Interpolação de strings
// - Conversão de tipos usando int.Parse()

Console.WriteLine("Qual é o seu nome:");

string nome = Console.ReadLine() ?? "Aventureiro";

Console.WriteLine("\nQual sua idade:");
int idade = int.Parse(Console.ReadLine() ?? "0");

int hp = 100;

Console.WriteLine($"\nNome: {nome}\nIdade: {idade}\nHP: {hp}");

Console.WriteLine("\nEscolha sua classe:\n1 - Guerreiro \t→\tHP = 150\n2 - Arqueiro \t→\tHP = 100\n3-  Mago \t→\tHP = 70");

int escolha = int.Parse(Console.ReadLine() ?? "0");
string classe = "";

if(escolha == 1)
{
    Console.WriteLine("Você escolheu ser um Guerreiro!");
    hp = 150;
    classe = "Guerreiro";
    Console.WriteLine($"HP Atual: {hp}");
}

else if (escolha == 2)

{
    Console.WriteLine("Você escolheu ser um Arqueiro!");
    hp = 100;
    classe = "Arqueiro";
    Console.WriteLine($"HP Atual: {hp}");
}

else if (escolha == 3)

{
    Console.WriteLine("Você escolheu ser um Mago!");
    hp = 70;
    classe = "Mago";
    Console.WriteLine($"HP Atual: {hp}");
}

Console.WriteLine("\nPersonagem criado!\n");
Console.WriteLine($"Nome: {nome}\nIdade: {idade}\nClasse: {classe}\nHP: {hp}");

bool jogando = true;

while (jogando)
{
    Console.WriteLine("\n====================");
    Console.WriteLine("   C# RPG ADVENTURE");
    Console.WriteLine("====================");

    Console.WriteLine("\nO que deseja fazer?");
    Console.WriteLine("1 - Explorar");
    Console.WriteLine("2 - Ver personagem");
    Console.WriteLine("3 - Sair");

    Console.Write("Escolha: ");

    int opcao = int.Parse(Console.ReadLine() ?? "0");

    switch (opcao)
    {
        case 1:
            Console.WriteLine("Você entrou na floresta...");
            break;

        case 2:
            Console.WriteLine("\n=== FICHA DO PERSONAGEM ===");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine($"Classe: {classe}");
            Console.WriteLine($"HP: {hp}");
            break;

        case 3:
            Console.WriteLine("Até a próxima, aventureiro!");
            jogando = false;
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}

console.WriteLine("teste branch");
