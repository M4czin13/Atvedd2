using ProjetoTransporte.Models;

namespace ProjetoTransporte.Controllers;

/// <summary>
/// Controlador principal da operação de fretamento entre aeroportos.
/// Gerencia a frota, as garagens (pilhas), a jornada diária e o histórico de viagens.
/// </summary>
public class ControleTransporte
{
    private readonly List<Veiculo> _frota;
    private readonly List<Garagem> _garagens;
    private readonly List<Viagem> _viagens;
    private int _proximoIdViagem;

    public bool JornadaIniciada { get; private set; }
    public IReadOnlyList<Veiculo> Frota => _frota.AsReadOnly();
    public IReadOnlyList<Garagem> Garagens => _garagens.AsReadOnly();
    public IReadOnlyList<Viagem> Viagens => _viagens.AsReadOnly();

    public ControleTransporte()
    {
        _frota = new List<Veiculo>();
        _garagens = new List<Garagem>();
        _viagens = new List<Viagem>();
        _proximoIdViagem = 1;
        JornadaIniciada = false;

        InicializarDadosPadrao();
    }

    /// <summary>
    /// Carrega o cenário inicial da empresa: 2 garagens (Congonhas e Guarulhos) e 8 vans (1 a 8).
    /// </summary>
    private void InicializarDadosPadrao()
    {
        _garagens.Add(new Garagem(1, "Congonhas"));
        _garagens.Add(new Garagem(2, "Guarulhos"));

        for (int i = 1; i <= 8; i++)
        {
            _frota.Add(new Veiculo(i, $"VAN-{i:D4}", 15));
        }
    }

    public Veiculo? BuscarVeiculo(int id)
    {
        return _frota.FirstOrDefault(v => v.Id == id);
    }

    public Garagem? BuscarGaragem(int id)
    {
        return _garagens.FirstOrDefault(g => g.Id == id);
    }

    public int ProximoIdVeiculo()
    {
        return _frota.Count == 0 ? 1 : _frota.Max(v => v.Id) + 1;
    }

    public int ProximoIdGaragem()
    {
        return _garagens.Count == 0 ? 1 : _garagens.Max(g => g.Id) + 1;
    }

    /// <summary>
    /// Cadastra um novo veículo na frota (permitido apenas com a jornada encerrada).
    /// </summary>
    public bool CadastrarVeiculo(Veiculo veiculo)
    {
        ArgumentNullException.ThrowIfNull(veiculo);

        if (JornadaIniciada)
            throw new InvalidOperationException("Não é permitido cadastrar veículos com a jornada diária em andamento.");

        if (_frota.Any(v => v.Id == veiculo.Id || v.Placa.Equals(veiculo.Placa, StringComparison.OrdinalIgnoreCase)))
            return false;

        _frota.Add(veiculo);
        return true;
    }

    /// <summary>
    /// Cadastra uma nova garagem/aeroporto (permitido apenas com a jornada encerrada).
    /// </summary>
    public bool CadastrarGaragem(Garagem garagem)
    {
        ArgumentNullException.ThrowIfNull(garagem);

        if (JornadaIniciada)
            throw new InvalidOperationException("Não é permitido cadastrar garagens com a jornada diária em andamento.");

        if (_garagens.Any(g => g.Id == garagem.Id || g.Nome.Equals(garagem.Nome, StringComparison.OrdinalIgnoreCase)))
            return false;

        _garagens.Add(garagem);
        return true;
    }

    /// <summary>
    /// Inicia a jornada diária distribuindo os veículos alternadamente entre as garagens.
    /// </summary>
    public void IniciarJornada()
    {
        if (JornadaIniciada)
            throw new InvalidOperationException("A jornada diária já está iniciada.");

        if (_garagens.Count < 2)
            throw new InvalidOperationException("São necessárias pelo menos 2 garagens cadastradas para iniciar a jornada.");

        if (_frota.Count == 0)
            throw new InvalidOperationException("É necessário ter pelo menos 1 veículo cadastrado para iniciar a jornada.");

        foreach (var garagem in _garagens)
        {
            garagem.Limpar();
        }

        _viagens.Clear();
        _proximoIdViagem = 1;

        foreach (var veiculo in _frota)
        {
            veiculo.ZerarPassageiros();
        }

        // Distribuição alternada (Round-Robin) dos veículos entre as garagens
        var frotaOrdenada = _frota.OrderBy(v => v.Id).ToList();
        for (int i = 0; i < frotaOrdenada.Count; i++)
        {
            int indiceGaragem = i % _garagens.Count;
            _garagens[indiceGaragem].Estacionar(frotaOrdenada[i]);
        }

        JornadaIniciada = true;
    }

    /// <summary>
    /// Encerra a jornada diária, retorna o consolidado de passageiros por veículo
    /// e realiza a limpeza das ocorrências das viagens anteriores.
    /// </summary>
    public List<(Veiculo Veiculo, int PassageirosTransportados)> EncerrarJornada()
    {
        if (!JornadaIniciada)
            throw new InvalidOperationException("Não há jornada diária em andamento para encerrar.");

        var relatorio = _frota
            .OrderBy(v => v.Id)
            .Select(v => (Veiculo: v, PassageirosTransportados: v.PassageirosTransportados))
            .ToList();

        // Limpeza das ocorrências das viagens anteriores e reset da jornada
        _viagens.Clear();
        _proximoIdViagem = 1;

        foreach (var veiculo in _frota)
        {
            veiculo.ZerarPassageiros();
        }

        foreach (var garagem in _garagens)
        {
            garagem.Limpar();
        }

        JornadaIniciada = false;

        return relatorio;
    }

    /// <summary>
    /// Libera o próximo veículo da pilha da garagem de origem com lotação completa
    /// rumo à garagem de destino, estacionando-o na pilha de destino ao chegar.
    /// </summary>
    public Viagem LiberarViagem(int idOrigem, int idDestino)
    {
        if (!JornadaIniciada)
            throw new InvalidOperationException("A jornada diária ainda não foi iniciada. Inicie a jornada antes de liberar viagens.");

        var origem = BuscarGaragem(idOrigem)
            ?? throw new ArgumentException("Garagem de origem não encontrada.", nameof(idOrigem));

        var destino = BuscarGaragem(idDestino)
            ?? throw new ArgumentException("Garagem de destino não encontrada.", nameof(idDestino));

        if (origem.Id == destino.Id)
            throw new InvalidOperationException("A garagem de origem e a garagem de destino devem ser diferentes.");

        if (!origem.TemVeiculos())
            throw new InvalidOperationException($"Estacionamento de '{origem.Nome}' vazio! Uma nova viagem só pode ser iniciada desta origem quando um veículo retornar à garagem.");

        // Retira do topo da pilha da garagem de origem (Pop)
        Veiculo veiculo = origem.LiberarVeiculo();

        // Sai com lotação completa e estaciona no topo da pilha da garagem de destino (Push)
        int passageiros = veiculo.Lotacao;
        destino.Estacionar(veiculo);
        veiculo.RegistrarPassageiros(passageiros);

        var viagem = new Viagem(_proximoIdViagem++, origem, destino, veiculo, passageiros, DateTime.Now);
        _viagens.Add(viagem);

        return viagem;
    }

    public int QtdeViagens(int idOrigem, int idDestino)
    {
        ValidarTrecho(idOrigem, idDestino);
        return _viagens.Count(v => v.Origem.Id == idOrigem && v.Destino.Id == idDestino);
    }

    public List<Viagem> ListarViagens(int idOrigem, int idDestino)
    {
        ValidarTrecho(idOrigem, idDestino);
        return _viagens
            .Where(v => v.Origem.Id == idOrigem && v.Destino.Id == idDestino)
            .ToList();
    }

    public int QtdePassageirosTransportados(int idOrigem, int idDestino)
    {
        ValidarTrecho(idOrigem, idDestino);
        return _viagens
            .Where(v => v.Origem.Id == idOrigem && v.Destino.Id == idDestino)
            .Sum(v => v.QtdePassageiros);
    }

    private void ValidarTrecho(int idOrigem, int idDestino)
    {
        if (BuscarGaragem(idOrigem) is null)
            throw new ArgumentException("Garagem de origem não encontrada.", nameof(idOrigem));
        if (BuscarGaragem(idDestino) is null)
            throw new ArgumentException("Garagem de destino não encontrada.", nameof(idDestino));
        if (idOrigem == idDestino)
            throw new InvalidOperationException("A origem e o destino devem ser garagens diferentes.");
    }
}
