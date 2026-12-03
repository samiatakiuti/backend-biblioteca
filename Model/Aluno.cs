using System.ComponentModel.DataAnnotations;

namespace Alunos.Model;

public class Aluno
{
    private int _idAluno;
    private string _matricula = string.Empty;
    private string _nome = string.Empty;
    private DateOnly? _dataNascimento;
    private string _email = "";
    private string _telefone = "";

    public int IdAluno
    {
        get
        {
            return _idAluno;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("ID inválido.");
            }

            _idAluno = value;
        }
    }

    public string Matricula
    {
        get
        {
            return _matricula;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Matricula obrigatório.");
            }

            _matricula = value.Trim();
        }
    }

    public string Nome
    {
        get
        {
            return _nome;
        }
        private set
        {
            _nome = value;
        }
    }

    public DateOnly? DataNascimento
    {
        get
        {
            return _dataNascimento;
        }
        private set
        { 
            _dataNascimento = value;
            
        }
    }

    public string Email
    {
        get
        {
            return _email;
        }
        private set
        {
            _email = value;
        }
    }

    public string Telefone
    {
        get
        {
            return _telefone;
        }
        private set
        {
            _telefone= value;
        }
    }

    public Aluno(
        int idAluno,
        string matricula,
        string nome,
        DateOnly? dataNascimento,
        string email,
        string telefone)
    {
        IdAluno = idAluno;
        Matricula = matricula;
        Nome = nome;
        DataNascimento = dataNascimento;
        Email = email;
        Telefone = telefone;
    }

    public Aluno(
        string matricula,
        string nome,
        DateOnly? dataNascimento,
        string email,
        string telefone)
    {
        IdAluno = 0;
        Matricula = matricula;
        Nome = nome;
        DataNascimento = dataNascimento;
        Email = email;
        Telefone = telefone;
    }
}