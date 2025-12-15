namespace EliteMilitar.Domain.Entities;

public class Resposta
{
    public long IdResposta  { get; set; }
    public string IdQuestao { get; set; }
    public string DescricaoResposta { get; set; }
    public bool Ativo { get; set; }
}