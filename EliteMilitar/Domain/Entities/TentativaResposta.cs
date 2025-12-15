namespace EliteMilitar.Domain.Entities;

public class TentativaResposta
{
    public long IdTentativaResposta { get; set; }
    public long IdQuestao { get; set; }
    public long idResposta { get; set; }
    public DateTime RespondidoEm { get; set; }
}