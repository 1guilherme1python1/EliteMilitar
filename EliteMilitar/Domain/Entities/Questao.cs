namespace EliteMilitar.Domain.Entities;

public class Questao
{
    public long IdQuestao { get; set; }
    public long idTopicoQuestao { get; set; }
    public string EnunciadoQuestao { get; set; }
    public long NivelDificuldadeQuestao { get; set; }
    public long IdRespostaCorreta { get; set; }
    public bool Ativo { get; set; }
}