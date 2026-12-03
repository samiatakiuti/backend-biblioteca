using Alunos.Model;

namespace Alunos.DTOs;

public class AlunoRespostaDto
{
    public int IdAluno { get; private set; }
    public string Matricula { get; private set; }
    public string Nome { get; private set; }
    public DateOnly? DataNascimento { get; private set; }
    public string Email { get; private set; }
    public string Telefone { get; private set; }

    public AlunoRespostaDto(
        int idAluno,
        string matricula,
        string nome,
        string email,
        string telefone,
        DateOnly? dataNascimento)
    {
        IdAluno = idAluno;
        Matricula = matricula;
        Nome = nome;
        Email = email;
        Telefone = telefone;
        DataNascimento = dataNascimento;
    }

    public static AlunoRespostaDto DeAluno(Aluno Aluno)
    {
        return new AlunoRespostaDto(
            Aluno.IdAluno,
            Aluno.Matricula,
            Aluno.Nome,
            Aluno.Email,
            Aluno.Telefone,
            Aluno.DataNascimento
            
        );
    }
}