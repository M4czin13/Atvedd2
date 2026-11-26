namespace ProjetoTransporte.Models;

/// <summary>
/// Representa uma garagem (aeroporto) organizada como uma Pilha (LIFO),
/// onde os veículos estacionam de ré um na frente do outro com único acesso.
/// </summary>
public class Garagem
{
    private readonly Stack<Veiculo> _veiculos;

    public int Id { get; }
    public string Nome { get; set; }
    public IReadOnlyCollection<Veiculo> Veiculos => _veiculos;

    public Garagem(int id, string nome)
    {
        if (id <= 0)
            throw new ArgumentException("O ID da garagem deve ser maior que zero.", nameof(id));
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome da garagem/aeroporto é obrigatório.", nameof(nome));

        Id = id;
        Nome = nome.Trim();
        _veiculos = new Stack<Veiculo>();
    }

    /// <summary>
    /// Estaciona um veículo de ré no topo da pilha da garagem (Push).
    /// </summary>
    public void Estacionar(Veiculo veiculo)
    {
        ArgumentNullException.ThrowIfNull(veiculo);
        _veiculos.Push(veiculo);
    }

    /// <summary>
    /// Libera o veículo posicionado mais próximo à saída (topo da pilha - Pop).
    /// </summary>
    public Veiculo LiberarVeiculo()
    {
        if (_veiculos.Count == 0)
            throw new InvalidOperationException($"A garagem '{Nome}' está vazia. Aguarde o retorno de um veículo.");

        return _veiculos.Pop();
    }

    /// <summary>
    /// Consulta o próximo veículo que sairá da garagem sem removê-lo (Peek).
    /// </summary>
    public Veiculo? ProximoVeiculo()
    {
        return _veiculos.Count > 0 ? _veiculos.Peek() : null;
    }

    public bool TemVeiculos()
    {
        return _veiculos.Count > 0;
    }

    public int QtdeVeiculos()
    {
        return _veiculos.Count;
    }

    /// <summary>
    /// Retorna a soma da lotação de todos os veículos estacionados nesta garagem.
    /// </summary>
    public int PotencialTransporte()
    {
        return _veiculos.Sum(v => v.Lotacao);
    }

    public void Limpar()
    {
        _veiculos.Clear();
    }

    public override string ToString()
    {
        return $"[{Id}] {Nome} (Veículos: {QtdeVeiculos()} | Potencial: {PotencialTransporte()} pass.)";
    }

    public override bool Equals(object? obj)
    {
        return obj is Garagem other && Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
