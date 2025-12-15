namespace Microondas.Domain.Entities;

public class ProgramaAquecimento
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Alimento { get; set; } = string.Empty;
    public int Tempo { get; set; }
    public int Potencia { get; set; }
    public string StringAquecimento { get; set; } = string.Empty;
    public string? Instrucoes { get; set; }
    public bool Customizado { get; set; }
    
    public ProgramaAquecimento() { }

    public ProgramaAquecimento(string nome, string alimento, int tempo, int potencia, string stringAquecimento, string? instrucoes, bool customizado)
    {
        Nome = nome;
        Alimento = alimento;
        Tempo = tempo;
        Potencia = potencia;
        StringAquecimento = stringAquecimento;
        Instrucoes = instrucoes;
        Customizado = customizado;
    }
}
