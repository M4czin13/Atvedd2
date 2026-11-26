namespace ProjetoTransporte.Models;

/// <summary>
/// Representa o registro de uma viagem realizada entre uma garagem de origem e uma de destino.
/// </summary>
public class Viagem
{
    public int Id { get; }
    public Garagem Origem { get; }
    public Garagem Destino { get; }
    public Veiculo Veiculo { get; }
    public int QtdePassageiros { get; }
    public DateTime DataHora { get; }

    public Viagem(int id, Garagem origem, Garagem destino, Veiculo veiculo, int qtdePassageiros, DateTime dataHora)
    {
        ArgumentNullException.ThrowIfNull(origem);
        ArgumentNullException.ThrowIfNull(destino);
        ArgumentNullException.ThrowIfNull(veiculo);

        if (id <= 0)
            throw new ArgumentException("O ID da viagem deve ser maior que zero.", nameof(id));
        if (qtdePassageiros <= 0)
            throw new ArgumentException("A quantidade de passageiros deve ser maior que zero.", nameof(qtdePassageiros));

        Id = id;
        Origem = origem;
        Destino = destino;
        Veiculo = veiculo;
        QtdePassageiros = qtdePassageiros;
        DataHora = dataHora;
    }

    public override string ToString()
    {
        return $"Viagem #{Id:D3} | {DataHora:dd/MM/yyyy HH:mm:ss} | {Origem.Nome} -> {Destino.Nome} | Van #{Veiculo.Id:D2} ({Veiculo.Placa}) | Passageiros: {QtdePassageiros}";
    }
}
