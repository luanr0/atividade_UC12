using SistemaControleClientes; // Importa o namespace das classes

Console.WriteLine("Seja bem-vindo(a) ao Sistema de Controle de Clientes!");
Console.WriteLine("---------------------------------------------------");
Console.Write("Você deseja cadastrar Pessoa Física (F) ou Pessoa Jurídica (J)? ");
string tipoCliente = Console.ReadLine().ToUpper(); // Entrada de dados e Estrutura Condicional

if (tipoCliente == "F")
{
    // Instanciação da Pessoa Física
    PessoaFisica pf = new PessoaFisica();

    Console.WriteLine("\n--- Cadastro de Pessoa Física ---");
    Console.Write("Digite o Nome: ");
    pf.nome = Console.ReadLine();
    Console.Write("Digite o Endereço: ");
    pf.endereco = Console.ReadLine();
    Console.Write("Digite o CPF: ");
    pf.cpf = Console.ReadLine();
    Console.Write("Digite o RG: ");
    pf.rg = Console.ReadLine();

    // Entrada de dados para o cálculo (utiliza TryParse para segurança)
    Console.Write("Digite o Valor da Compra/Serviço: ");
    if (float.TryParse(Console.ReadLine(), out float valorPF))
    {
        // Chama o método Pagar_Imposto (que está polimórfico)
        pf.Pagar_Imposto(valorPF);
        // Saída de dados
        pf.MostrarResultado();
    }
    else
    {
        Console.WriteLine("ERRO: Valor inválido inserido.");
    }
}
else if (tipoCliente == "J")
{
    // Instanciação da Pessoa Jurídica
    PessoaJuridica pj = new PessoaJuridica();

    Console.WriteLine("\n--- Cadastro de Pessoa Jurídica ---");
    Console.Write("Digite o Nome da Empresa: ");
    pj.nome = Console.ReadLine();
    Console.Write("Digite o Endereço: ");
    pj.endereco = Console.ReadLine();
    Console.Write("Digite o CNPJ: ");
    pj.cnpj = Console.ReadLine();
    Console.Write("Digite a Inscrição Estadual (IE): ");
    pj.ie = Console.ReadLine();

    // Entrada de dados para o cálculo (utiliza TryParse para segurança)
    Console.Write("Digite o Valor da Compra/Serviço: ");
    if (float.TryParse(Console.ReadLine(), out float valorPJ))
    {
        // Chama o método Pagar_Imposto (que está polimórfico)
        pj.Pagar_Imposto(valorPJ);
        // Saída de dados
        pj.MostrarResultado();
    }
    else
    {
        Console.WriteLine("ERRO: Valor inválido inserido.");
    }
}
else
{
    Console.WriteLine("Opção inválida. Digite 'F' para Pessoa Física ou 'J' para Pessoa Jurídica.");
}