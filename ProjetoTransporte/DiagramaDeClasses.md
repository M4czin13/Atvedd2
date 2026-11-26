# Diagrama de Classes — 11 — Projeto Transporte (Pilhas)

## 1. Visão Geral da Arquitetura
O domínio foi modelado utilizando **Orientação a Objetos** e a estrutura de dados **Pilha (`Stack<Veiculo>`)** para representar cada garagem (aeroporto), refletindo a restrição física de estacionamento de ré em fila única com um único ponto de entrada/saída (**LIFO — Last-In, First-Out**).

### Classes do Domínio e Controle
- **`Veiculo`**: Representa cada van da frota (numeradas inicialmente de 1 a 8), armazenando sua identificação, placa, lotação máxima e o acumulador de passageiros transportados na jornada atual.
- **`Garagem`**: Representa cada terminal/aeroporto (inicialmente Congonhas e Guarulhos). Encapsula internamente uma `Stack<Veiculo>`, expondo operações de domínio (`Estacionar`, `LiberarVeiculo`, `PotencialTransporte`, `QtdeVeiculos`).
- **`Viagem`**: Registra cada deslocamento efetuado entre uma `Garagem` de origem e uma `Garagem` de destino por um `Veiculo` com lotação completa.
- **`ControleTransporte`**: Orquestra as coleções (`Frota`, `Garagens`, `Viagens`), o estado da jornada diária (`JornadaIniciada`), a distribuição alternada dos veículos no início do dia e a limpeza das ocorrências no encerramento.
- **`Program`**: Camada de apresentação (Console Application) com o menu seletor de `0` a `9`.

---

## 2. Diagrama de Classes (Mermaid)

```mermaid
classDiagram
    class Veiculo {
        -int id
        -string placa
        -int lotacao
        -int passageirosTransportados
        +int Id
        +string Placa
        +int Lotacao
        +int PassageirosTransportados
        +Veiculo(id: int, placa: string, lotacao: int)
        +RegistrarPassageiros(quantidade: int) void
        +ZerarPassageiros() void
        +ToString() string
        +Equals(obj: object?) bool
        +GetHashCode() int
    }

    class Garagem {
        -Stack~Veiculo~ _veiculos
        -int id
        -string nome
        +int Id
        +string Nome
        +IReadOnlyCollection~Veiculo~ Veiculos
        +Garagem(id: int, nome: string)
        +Estacionar(veiculo: Veiculo) void
        +LiberarVeiculo() Veiculo
        +ProximoVeiculo() Veiculo?
        +TemVeiculos() bool
        +QtdeVeiculos() int
        +PotencialTransporte() int
        +Limpar() void
        +ToString() string
    }

    class Viagem {
        -int id
        -Garagem origem
        -Garagem destino
        -Veiculo veiculo
        -int qtdePassageiros
        -DateTime dataHora
        +int Id
        +Garagem Origem
        +Garagem Destino
        +Veiculo Veiculo
        +int QtdePassageiros
        +DateTime DataHora
        +Viagem(id: int, origem: Garagem, destino: Garagem, veiculo: Veiculo, qtdePassageiros: int, dataHora: DateTime)
        +ToString() string
    }

    class ControleTransporte {
        -List~Veiculo~ _frota
        -List~Garagem~ _garagens
        -List~Viagem~ _viagens
        -int _proximoIdViagem
        +bool JornadaIniciada
        +IReadOnlyList~Veiculo~ Frota
        +IReadOnlyList~Garagem~ Garagens
        +IReadOnlyList~Viagem~ Viagens
        +ControleTransporte()
        +CadastrarVeiculo(veiculo: Veiculo) bool
        +CadastrarGaragem(garagem: Garagem) bool
        +IniciarJornada() void
        +EncerrarJornada() List~ValueTuple~
        +LiberarViagem(idOrigem: int, idDestino: int) Viagem
        +QtdeViagens(idOrigem: int, idDestino: int) int
        +ListarViagens(idOrigem: int, idDestino: int) List~Viagem~
        +QtdePassageirosTransportados(idOrigem: int, idDestino: int) int
    }

    Garagem "1" o-- "0..*" Veiculo : empilha (Stack<Veiculo>)
    Viagem "*" --> "1" Garagem : origem
    Viagem "*" --> "1" Garagem : destino
    Viagem "*" --> "1" Veiculo : realizada por
    ControleTransporte "1" *-- "*" Veiculo : gerencia frota
    ControleTransporte "1" *-- "*" Garagem : gerencia garagens
    ControleTransporte "1" *-- "*" Viagem : registra viagens
```
