namespace EliteMilitar.Domain.Entities;

public class UsuarioPlano
{
    public long IdUsuarioPlano { get; private set; }
    public long IdUsuario { get; private set; }
    public long IdPlano { get; private set; }
    public float PrecoContratado { get; private set; }
    public DateTime IniciadoEm { get; private set; }
    public DateTime FinalizadoEm { get; private set; }
    public bool Ativo { get; private set; }
}