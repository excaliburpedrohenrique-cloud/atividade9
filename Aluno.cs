public class Aluno
{
    public string Nome {get; set;}
    public string sobrenome {get; set;}
    public int Idade {get; set;}
    public string Curso {get; set;}

    public string ExibirInformacoes()
    {
        return $"Nome completo do aluno: {Nome} {sobrenome}  | Idade: {Idade} | Curso Matriculado: {Curso}";
    }


}