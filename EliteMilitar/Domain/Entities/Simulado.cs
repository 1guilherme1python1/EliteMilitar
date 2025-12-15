namespace EliteMilitar.Domain.Entities;

public class Simulado
{
    public long IdSimulado  { get; set; }
    public long IdMateriaSimulado { get; set; }
    public string NomeSimulado { get; set; }
    public string DescricaoSimulado { get; set; }
    public int TempoMinutosSimulado { get; set; }
    public int QuantidadeQuestoesSimulado { get; set; }
    public DateTime CriadoEm { get; set; }
    public bool Ativo { get; set; } 
}