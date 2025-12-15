namespace EliteMilitar.Domain.Entities;

public class Plano
{
    public long IdPlano { get; set; }
    public string NomePlano { get; set; }
    public string DescricaoPlano { get; set; }
    public DateTime CriadoEm { get; set; }
}