namespace EliteMilitar.Domain.Entities;

public class Usuario
{
    public long IdUsuario { get; private set; }
    public string NomeUsuario { get; private set; }
    public string EmailUsuario { get; private set; }
    public string SenhaUsuario { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public bool Ativo { get; private set; }
    
    protected Usuario(){}

    public Usuario(
        string nomeUsuario,
        string emailUsuario,
        string senhaUsuario
        )
    {
        NomeUsuario  = nomeUsuario;
        EmailUsuario = emailUsuario;
        SenhaUsuario = senhaUsuario;
    }
}