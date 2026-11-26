using System.Text;
using ProjetoTransporte.Controllers;
using ProjetoTransporte.Models;

namespace ProjetoTransporte;

internal class Program
{
    private static readonly ControleTransporte Controle = new();

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        int opcao;
        do
        {
            ExibirCabecalho();
            ExibirMenu();
            opcao = LerInteiro("Escolha uma opção: ");
            Console.WriteLine();

            try
            {
                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Encerrando o sistema Projeto Transporte. Até logo!");
                        break;
                    case 1:
                        OpcaoCadastrarVeiculo();
                        break;
                    case 2:
                        OpcaoCadastrarGaragem();
                        break;
                    case 3:
                        OpcaoIniciarJornada();
                        break;
                    case 4:
                        OpcaoEncerrarJornada();
                        break;
                    case 5:
                        OpcaoLiberarViagem();
                        break;
                    case 6:
                        OpcaoListarVeiculosGaragem();
                        break;
                    case 7:
                        OpcaoInformarQtdeViagens();
                        break;
                    case 8:
                        OpcaoListarViagens();
                        break;
                    case 9:
                        OpcaoInformarQtdePassageiros();
                        break;
                    default:
                        ExibirAviso("Opção inválida! Informe um número de 0 a 9.");
                        break;
                }
            }
            catch (Exception ex)
            {
                ExibirErro(ex.Message);
            }

            if (opcao != 0)
            {
                Console.WriteLine("
Pressione qualquer tecla para continuar...");
                Console.ReadKey(true);
            }

        } while (opcao != 0);
    }

    private static void ExibirCabecalho()
    {
        Console.Clear();
        string statusJornada = Controle.JornadaIniciada ? "INICIADA (EM OPERAÇÃO)" : "ENCERRADA";
        Console.WriteLine("=========================================================================");
        Console.WriteLine("                 PROJETO TRANSPORTE — CONTROLE DE FROTA                  ");
        Console.WriteLine("=========================================================================");
        Console.WriteLine($" Jornada: {statusJornada,-24} | Frota: {Controle.Frota.Count} vans | Garagens: {Controle.Garagens.Count}");
        Console.WriteLine("=========================================================================");
    }

    private static void ExibirMenu()
    {
        Console.WriteLine(" 0. Finalizar");
        Console.WriteLine(" 1. Cadastrar veículo");
        Console.WriteLine(" 2. Cadastrar garagem");
        Console.WriteLine(" 3. Iniciar jornada");
        Console.WriteLine(" 4. Encerrar jornada");
        Console.WriteLine(" 5. Liberar viagem de uma determinada origem para um determinado destino");
        Console.WriteLine(" 6. Listar veículos em determinada garagem");
        Console.WriteLine(" 7. Informar quantidade de viagens efetuadas (origem -> destino)");
        Console.WriteLine(" 8. Listar viagens efetuadas (origem -> destino)");
        Console.WriteLine(" 9. Informar quantidade de passageiros transportados (origem -> destino)");
        Console.WriteLine("-------------------------------------------------------------------------");
    }

    private static void OpcaoCadastrarVeiculo()
    {
        Console.WriteLine("--- 1. CADASTRAR VEÍCULO ---");
        if (Controle.JornadaIniciada)
        {
            ExibirErro("Cadastros de novos veículos só podem ser realizados com a jornada diária encerrada.");
            return;
        }

        int sugestaoId = Controle.ProximoIdVeiculo();
        int id = LerInteiro($"Número/ID do veículo (sugestão {sugestaoId}): ");
        string placa = LerTexto("Placa / Identificação (ex: VAN-0009): ");
        int lotacao = LerInteiro("Lotação máxima de passageiros: ");

        var veiculo = new Veiculo(id, placa, lotacao);
        if (Controle.CadastrarVeiculo(veiculo))
        {
            ExibirSucesso($"Veículo cadastrado com sucesso: {veiculo}");
        }
        else
        {
            ExibirErro("Já existe um veículo cadastrado com este ID ou placa.");
        }
    }

    private static void OpcaoCadastrarGaragem()
    {
        Console.WriteLine("--- 2. CADASTRAR GARAGEM ---");
        if (Controle.JornadaIniciada)
        {
            ExibirErro("Cadastros de novas garagens só podem ser realizados com a jornada diária encerrada.");
            return;
        }

        int sugestaoId = Controle.ProximoIdGaragem();
        int id = LerInteiro($"ID da garagem (sugestão {sugestaoId}): ");
        string nome = LerTexto("Nome da garagem / aeroporto (ex: Viracopos): ");

        var garagem = new Garagem(id, nome);
        if (Controle.CadastrarGaragem(garagem))
        {
            ExibirSucesso($"Garagem cadastrada com sucesso: [{garagem.Id}] {garagem.Nome}");
        }
        else
        {
            ExibirErro("Já existe uma garagem cadastrada com este ID ou nome.");
        }
    }

    private static void OpcaoIniciarJornada()
    {
        Console.WriteLine("--- 3. INICIAR JORNADA ---");
        Controle.IniciarJornada();
        ExibirSucesso("Jornada diária iniciada! Veículos distribuídos alternadamente entre as garagens:
");

        foreach (var garagem in Controle.Garagens)
        {
            Console.WriteLine($"  > {garagem}");
            if (garagem.TemVeiculos())
            {
                var lista = garagem.Veiculos.Select(v => $"#{v.Id:D2} ({v.Placa})");
                Console.WriteLine($"    Pilha (Topo -> Base): {string.Join(" -> ", lista)}");
            }
        }
    }

    private static void OpcaoEncerrarJornada()
    {
        Console.WriteLine("--- 4. ENCERRAR JORNADA ---");
        var relatorio = Controle.EncerrarJornada();

        Console.WriteLine("Relatório de Passageiros Transportados (Veículo a Veículo):");
        Console.WriteLine("-------------------------------------------------------------------------");
        int totalPassageiros = 0;

        foreach (var item in relatorio)
        {
            Console.WriteLine($"  Van #{item.Veiculo.Id:D2} ({item.Veiculo.Placa,-8}) | Lotação: {item.Veiculo.Lotacao,2} | Passageiros transportados: {item.PassageirosTransportados}");
            totalPassageiros += item.PassageirosTransportados;
        }

        Console.WriteLine("-------------------------------------------------------------------------");
        Console.WriteLine($"  TOTAL GERAL DE PASSAGEIROS TRANSPORTADOS NA JORNADA: {totalPassageiros}");
        ExibirSucesso("
Jornada encerrada e ocorrências das viagens anteriores limpas com sucesso.");
    }

    private static void OpcaoLiberarViagem()
    {
        Console.WriteLine("--- 5. LIBERAR VIAGEM ---");
        if (!Controle.JornadaIniciada)
        {
            ExibirErro("Uma viagem só pode ser liberada quando a jornada diária foi iniciada.");
            return;
        }

        ExibirGaragensDisponiveis();
        int idOrigem = LerInteiro("Informe o ID da garagem de ORIGEM: ");
        int idDestino = LerInteiro("Informe o ID da garagem de DESTINO: ");

        var viagem = Controle.LiberarViagem(idOrigem, idDestino);
        ExibirSucesso($"Viagem liberada e concluída com sucesso!
  {viagem}");
    }

    private static void OpcaoListarVeiculosGaragem()
    {
        Console.WriteLine("--- 6. LISTAR VEÍCULOS EM DETERMINADA GARAGEM ---");
        ExibirGaragensDisponiveis();
        int idGaragem = LerInteiro("Informe o ID da garagem: ");

        var garagem = Controle.BuscarGaragem(idGaragem);
        if (garagem is null)
        {
            ExibirErro("Garagem não encontrada.");
            return;
        }

        Console.WriteLine($"
Garagem: [{garagem.Id}] {garagem.Nome}");
        Console.WriteLine($"Quantidade de veículos estacionados: {garagem.QtdeVeiculos()}");
        Console.WriteLine($"Potencial total de transporte:      {garagem.PotencialTransporte()} passageiros");
        Console.WriteLine("-------------------------------------------------------------------------");

        if (!garagem.TemVeiculos())
        {
            Console.WriteLine("  (Nenhum veículo estacionado nesta garagem no momento.)");
            return;
        }

        int posicao = 1;
        foreach (var veiculo in garagem.Veiculos)
        {
            string marcador = posicao == 1 ? " [TOPO - PRÓXIMO A SAIR]" : string.Empty;
            Console.WriteLine($"  {posicao}º | {veiculo}{marcador}");
            posicao++;
        }
    }

    private static void OpcaoInformarQtdeViagens()
    {
        Console.WriteLine("--- 7. QUANTIDADE DE VIAGENS EFETUADAS (ORIGEM -> DESTINO) ---");
        ExibirGaragensDisponiveis();
        int idOrigem = LerInteiro("Informe o ID da garagem de ORIGEM: ");
        int idDestino = LerInteiro("Informe o ID da garagem de DESTINO: ");

        int qtde = Controle.QtdeViagens(idOrigem, idDestino);
        var origem = Controle.BuscarGaragem(idOrigem)!;
        var destino = Controle.BuscarGaragem(idDestino)!;

        Console.WriteLine($"
Trecho: {origem.Nome} -> {destino.Nome}");
        Console.WriteLine($"Quantidade de viagens efetuadas: {qtde}");
    }

    private static void OpcaoListarViagens()
    {
        Console.WriteLine("--- 8. LISTAR VIAGENS EFETUADAS (ORIGEM -> DESTINO) ---");
        ExibirGaragensDisponiveis();
        int idOrigem = LerInteiro("Informe o ID da garagem de ORIGEM: ");
        int idDestino = LerInteiro("Informe o ID da garagem de DESTINO: ");

        var viagens = Controle.ListarViagens(idOrigem, idDestino);
        var origem = Controle.BuscarGaragem(idOrigem)!;
        var destino = Controle.BuscarGaragem(idDestino)!;

        Console.WriteLine($"
Viagens registradas no trecho {origem.Nome} -> {destino.Nome}:");
        Console.WriteLine("-------------------------------------------------------------------------");

        if (viagens.Count == 0)
        {
            Console.WriteLine("  Nenhuma viagem efetuada neste trecho até o momento.");
            return;
        }

        foreach (var viagem in viagens)
        {
            Console.WriteLine($"  {viagem}");
        }
    }

    private static void OpcaoInformarQtdePassageiros()
    {
        Console.WriteLine("--- 9. QUANTIDADE DE PASSAGEIROS TRANSPORTADOS (ORIGEM -> DESTINO) ---");
        ExibirGaragensDisponiveis();
        int idOrigem = LerInteiro("Informe o ID da garagem de ORIGEM: ");
        int idDestino = LerInteiro("Informe o ID da garagem de DESTINO: ");

        int totalPassageiros = Controle.QtdePassageirosTransportados(idOrigem, idDestino);
        var origem = Controle.BuscarGaragem(idOrigem)!;
        var destino = Controle.BuscarGaragem(idDestino)!;

        Console.WriteLine($"
Trecho: {origem.Nome} -> {destino.Nome}");
        Console.WriteLine($"Total de passageiros transportados: {totalPassageiros}");
    }

    private static void ExibirGaragensDisponiveis()
    {
        Console.WriteLine("Garagens cadastradas:");
        foreach (var garagem in Controle.Garagens)
        {
            Console.WriteLine($"  {garagem}");
        }
        Console.WriteLine();
    }

    private static int LerInteiro(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int valor))
                return valor;

            ExibirAviso("Valor inválido. Digite um número inteiro.");
        }
    }

    private static string LerTexto(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entrada))
                return entrada.Trim();

            ExibirAviso("Entrada vazia. Por favor, digite um texto válido.");
        }
    }

    private static void ExibirSucesso(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(mensagem);
        Console.ResetColor();
    }

    private static void ExibirAviso(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(mensagem);
        Console.ResetColor();
    }

    private static void ExibirErro(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERRO] {mensagem}");
        Console.ResetColor();
    }
}
