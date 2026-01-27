

using System.Diagnostics.Tracing;

Dictionary<string, List<int>> bandasCadastradas = new Dictionary<string, List<int>>();

bandasCadastradas.Add("Linkin Park", new List<int>{10, 5, 9 });
bandasCadastradas.Add("Pink Floyd", new List<int>());

exibirMenu();
void ExibirBoasVindas()
{
    String logo = @"
   
    ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░███████╗██╗░░░██╗
    ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗██╔════╝╚██╗░██╔╝
    ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║█████╗░░░╚████╔╝░
    ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║██╔══╝░░░░╚██╔╝░░
    ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝██║░░░░░░░░██║░░░
    ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░╚═╝░░░░░░░░╚═╝░░░
    ";
    String boasVindas = " \nBoas vindas ao Screen Sound";
    
    Console.WriteLine(logo);
    Console.WriteLine(boasVindas);
}

void exibirMenu()
{
    ExibirBoasVindas();
    String menu = @"
    -------- OPÇÕES --------
    1. Registra banda
    2. Listar todas as bandas
    3. Avaliar banda
    4. Exibir a média da banda    

    0. Sair";
    
    Console.WriteLine(menu);
    Console.Write("\nEscolha a opção desejada:");
    String escolha = Console.ReadLine()!;
    int opcaoEscolhida = int.Parse(escolha);

    switch (opcaoEscolhida)
    {
        case 1:
            registrarBandas();
        break;
        
        case 2:
            listarTodasAsBandas();
        break;
        
        case 3: AvaliarBanda(); 
        break;
        
        case 4: mediaDeAvaliacaoDaBanda(); 
        break;
        
        case 0: Console.WriteLine("Obrigado por utilizar nosso programa"); 
        break;
        
        default: Console.WriteLine("Opção Inválida"); 
        break;    
    }
    
}

void registrarBandas()
{
  cabecalhoFuncoes("Cadastro de bandas");
  Console.WriteLine("Digite o nome da banda que deseja cadastrar: ");
  String nomeBanda = Console.ReadLine()!;
  
  bandasCadastradas.Add(nomeBanda, new List<int>());
  Console.WriteLine($"A banda {nomeBanda} foi cadastrada com sucesso!");
  
  Thread.Sleep(2000);
  Console.Clear();
  exibirMenu();
}

void listarTodasAsBandas()
{
    cabecalhoFuncoes("Bandas cadastradas");

    foreach (String banda in bandasCadastradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    
    encerrarFuncao();
}

void AvaliarBanda()
{
    Console.Clear();
    cabecalhoFuncoes("Avaliação");
    
    Console.WriteLine("\n------ Bandas cadastradas ------");
    foreach (var banda in bandasCadastradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    
    Console.Write("\nDigite o nome da banda que deseja avaliar: ");
    string nomeBandaPesquisada = Console.ReadLine();
    
    
    if (bandasCadastradas.ContainsKey(nomeBandaPesquisada))
    {
        Console.WriteLine("\nDigite a nota que deseja dar para a banda: ");
        int nota = int.Parse(Console.ReadLine()!);
        bandasCadastradas[nomeBandaPesquisada].Add(nota);
        
        if (nota > 10 || nota < 0 )
        {
            Console.WriteLine("Você digitou uma nota inválida!");
            
        }
        
        
        Console.WriteLine($"\nA nota {nota} foi cadastrada com sucesso para a banda {nomeBandaPesquisada}");
        Thread.Sleep(4000);
        encerrarFuncao();
    }
    else
    {
        Console.WriteLine($"\nA banda {nomeBandaPesquisada} não foi encontrada");
        encerrarFuncao();
    }
}

void mediaDeAvaliacaoDaBanda()
{
    cabecalhoFuncoes("NOTAS BANDAS");
    foreach (String banda in bandasCadastradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    
    Console.WriteLine("\nDigite o nome da banda que você deseja ver a média: ");
    string bandaEscolhida = Console.ReadLine()!;

    if (bandasCadastradas.ContainsKey(bandaEscolhida))
    {
        List<int> notasBandas = bandasCadastradas[bandaEscolhida];
        Console.WriteLine($"A média da banda {bandaEscolhida} é: {notasBandas.Average()}");
        encerrarFuncao();
    }
    else
    {
        Console.WriteLine($"\nA banda {bandaEscolhida} não foi encontrada");
        encerrarFuncao();
    }
       
}


void cabecalhoFuncoes(String nomeDocabecalho)
{
    int quantidadeDeLetras = nomeDocabecalho.Length;
    Console.Clear();
    String asteriscos = String.Empty.PadLeft(quantidadeDeLetras, '*');
    
    Console.WriteLine(asteriscos);
    Console.WriteLine(nomeDocabecalho);
    Console.WriteLine(asteriscos + "\n");

}

void encerrarFuncao()
{
    Console.WriteLine("\nDigite uma tecla para voltar ao menu principal: ");
    Console.ReadKey();
    Console.Clear();
    exibirMenu();
}