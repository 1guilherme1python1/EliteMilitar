namespace EliteMilitar.Domain.Entities;

public class TentativaSimulado
{
    public long IdTentativaSimulado  { get; set; }
    public long idSimulado { get; set; }
    public long idUsuario { get; set; }
    public DateTime IniciadoEm { get; set; }
    public DateTime FinalizadoEm { get; set; }
    public int Pontuacao { get; set; }
}