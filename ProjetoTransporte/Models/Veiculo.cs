namespace ProjetoTransporte.Models;

/// <summary>
/// Representa um veículo (van) da frota de fretamento.
/// </summary>
public class Veiculo
{
    public int Id { get; }
    public string Placa { get; set; }
    public int Lotacao { get; set; }
    public int PassageirosTransportados { get; private set; }

    public Veiculo(int id, string placa, int lotacao)
    {
        if (id <= 0)
            throw new ArgumentException("O ID do veículo deve ser maior que zero.", nameof(id));
        if (string.IsNullOrWhiteSpace(placa))
            throw new ArgumentException("A placa/identificação do veículo é obrigatória.", nameof(placa));
        if (lotacao <= 0)
            throw new ArgumentException("A lotação do veículo deve ser maior que zero.", nameof(lotacao));

        Id = id;
        Placa = placa.Trim().ToUpperInvariant();
        Lotacao = lotacao;
        PassageirosTransportados = 0;
    }

    public void RegistrarPassageiros(int quantidade)
    {
        if (quantidade < 0)
            throw new ArgumentException("A quantidade de passageiros não pode ser negativa.", nameof(quantidade));

        PassageirosTransportados += quantidade;
    }

    public void ZerarPassageiros()
    {
        PassageirosTransportados = 0;
    }

    public override string ToString()
    {
        return $"Van #{Id:D2} | Placa: {Placa,-8} | Lotação: {Lotacao,2} pass. | Transportados na jornada: {PassageirosTransportados}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Veiculo other && Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
