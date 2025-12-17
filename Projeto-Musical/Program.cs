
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
        
        case 2: Console.WriteLine("Opção escolhida " + opcaoEscolhida); 
        break;
        
        case 3: Console.WriteLine("Opção escolhida " + opcaoEscolhida); 
        break;
        
        case 4: Console.WriteLine("Opção escolhida " + opcaoEscolhida); 
        break;
        
        case 0: Console.WriteLine("Obrigado por utilizar nosso programa"); 
        break;
        
        default: Console.WriteLine("Opção Inválida"); 
        break;    
    }
    
}

void registrarBandas()
{
  Console.Clear();
  Console.WriteLine("----- Cadastro de bandas -----");
  Console.WriteLine("Digite o nome da banda que deseja cadastrar: ");
  String nomeBanda = Console.ReadLine()!;

  Console.WriteLine($"A banda {nomeBanda} foi cadastrada com sucesso!");
  Thread.Sleep(2000);
  Console.Clear();
  exibirMenu();  
  
    
  
}