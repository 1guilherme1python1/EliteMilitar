namespace EliteMilitar.Domain.Entities;

public class PlanoPreco
{
    public long IdPlanoPreco { get; private set; }
    public long IdPlano { get; private set; }
    public float Preco { get; private set; }
    public DateTime ValidoDe { get; private set; }
    public DateTime ValidoAte { get; private set; }
}