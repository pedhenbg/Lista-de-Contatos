// See https://aka.ms/new-console-template for more information
List <(string Nome, string Telefone)> contatos = new List<(string, string )>();

while (true)
{
    Console.Clear();
    Console.WriteLine("Agenda de Contatos");
    Console.WriteLine("1-Adicionar contato");
    Console.WriteLine("2-Listar contatos");
    Console.WriteLine("3-Remover contato");
    Console.WriteLine("4-Buscar contato");
    Console.WriteLine("5-Sair");
    Console.Write("Escolha uma opção:");
    
    string opcao = Console.ReadLine();

    if (opcao == "1")
    {
        Console.Clear();
        Console.Write("Digite o nome do contato:");
        string nome = Console.ReadLine();
        Console.Write("Digite o telefone do contato:");
        string telefone = Console.ReadLine();
        contatos.Add((nome, telefone));
        Console.WriteLine("Contato adicionado com sucesso.\nPressione qualquer tecla para voltar ao menu.");
        Console.ReadKey();

    }
    else if (opcao == "2")
    {
        Console.Clear();
        Console.Write("======Lista de Contatos======");
        foreach (var contato in contatos)
        {
            Console.WriteLine($"\nNome: {contato.Nome}, Telefone: {contato.Telefone}");
        }
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
        Console.ReadKey();
    }
    else if (opcao == "3")
    {
        Console.Clear();
        Console.Write("Digite o nome do contato para remover");
        string nomeParaRemover = Console.ReadLine();

        var contatoParaRemover = contatos.FirstOrDefault(c => c.Nome.Equals(nomeParaRemover, StringComparison.OrdinalIgnoreCase));
        if(contatoParaRemover !=default)
        {
            contatos.Remove(contatoParaRemover);
            Console.WriteLine("\nContato removido com sucesso.");
        }
        else
        {
            Console.WriteLine("\nContato não encontrado.");
        }
        Console.WriteLine("Pressione qualquer tecla para voltar para o menu.");
        Console.ReadKey();
    }



    else if (opcao == "4")
    {
        Console.Clear();
        Console.Write("Digite o nome do contato para busca:");
        string buscacontato = Console.ReadLine();
        bool contatoFoiEncontrado = false;

        foreach (var contato in contatos)
        {
            if (contato.Nome.Equals(buscacontato, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\n======Resultado da Busca======");
                Console.WriteLine($"Nome: {contato.Nome}, Telefone: {contato.Telefone}");
                contatoFoiEncontrado = true;
                break;
            }
        }
        if (!contatoFoiEncontrado)
        {
            Console.WriteLine("\nNenhum contato foi encontrado");
        }
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
        Console.ReadKey();
    }

    else if (opcao == "5")
    {
        break;
    }

}