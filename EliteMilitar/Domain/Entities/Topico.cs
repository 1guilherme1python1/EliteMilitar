namespace EliteMilitar.Domain.Entities;

public class Topico
{
    public long IdTopico  { get; set; }
    public long IdMateria { get; set; }
    public string NomeTopico { get; set; }
    public string DescricaoTopico { get; set; }
    public bool Ativo { get; set; }
}