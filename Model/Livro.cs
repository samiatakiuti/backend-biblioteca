using System.ComponentModel.DataAnnotations;

namespace Livros.Model;

public class Livro
{
    private int _idLivro;
    private string _titulo = string.Empty;
    private string _autor = string.Empty;
    private string _editora = string.Empty;
    private int _anoPublicacao;
    private string _isbn = "";
    private int _quantidadeTotal;
    private int _quantidadeDisponivel;

    public int IdLivro
    {
        get { return _idLivro; }
        private set
        {
            if (value < 0) throw new ArgumentException("ID inválido.");
            _idLivro = value;
        }
    }

    public string Titulo
    {
        get { return _titulo; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Titulo obrigatório.");
            if (value.Trim().Length > 200)
                throw new ArgumentException("Titulo deve possuir no máximo 200 caracteres.");
            _titulo = value.Trim();
        }
    }

    public string Autor
    {
        get { return _autor; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Autor obrigatório.");
            _autor = value.Trim();
        }
    }

    public string Editora
    {
        get { return _editora; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Editora é obrigatório.");
            _editora = value.Trim();
        }
    }

    public int AnoPublicacao
    {
        get { return _anoPublicacao; }
        private set { _anoPublicacao = value; }
    }

    public string Isbn
    {
        get { return _isbn; }
        private set { _isbn = value.Trim(); }
    }

    public int QuantidadeTotal
    {
        get { return _quantidadeTotal; }
        private set { _quantidadeTotal = value; }
    }

    public int QuantidadeDisponivel
    {
        get { return _quantidadeDisponivel; }
        private set { _quantidadeDisponivel = value; }
    }

    public Livro(
        int idLivro,
        string titulo,
        string autor,
        string editora,
        int anoPublicacao,
        string isbn,
        int quantidadeTotal,
        int quantidadeDisponivel)
    {
        IdLivro = idLivro;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        AnoPublicacao = anoPublicacao;
        Isbn = isbn;
        QuantidadeTotal = quantidadeTotal;
        QuantidadeDisponivel = quantidadeDisponivel;
    }

    public Livro(
        string titulo,
        string autor,
        string editora,
        int anoPublicacao,
        string isbn,
        int quantidadeTotal,
        int quantidadeDisponivel)
        : this(0, titulo, autor, editora, anoPublicacao, isbn, quantidadeTotal, quantidadeDisponivel)
    {
    }
}