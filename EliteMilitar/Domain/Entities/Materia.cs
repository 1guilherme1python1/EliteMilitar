namespace EliteMilitar.Domain.Entities;

public class Materia
{
    public long IdMateria { get; set; }
    public string NomeMateria { get; set; }
    public string DescricaoMateria { get; set; }
    public bool Ativo { get; set; }
}