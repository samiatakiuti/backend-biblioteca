using sprint4.Data;
using Alunos.Model;
using Npgsql;

namespace Alunos.Repositories;

public class AlunoRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public AlunoRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<Aluno>> ListarAtivosAsync()
    {
        List<Aluno> alunos = new();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT
                id_aluno,
                matricula,
                nome,
                data_nascimento,
                email,
                telefone
            FROM aluno
            ORDER BY nome, id_aluno;
            """;

        await using NpgsqlCommand comando =
            new(sql, conexao);

        await using NpgsqlDataReader leitor =
            await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            int idAluno = leitor.GetInt32(0);
            string matricula = leitor.GetString(1);
            string nome = leitor.GetString(2);
            DateOnly? dataNascimento = leitor.IsDBNull(3)
                ? null
                : DateOnly.FromDateTime(leitor.GetDateTime(3));
            string email = leitor.GetString(4);
            string telefone = leitor.GetString(5);

            alunos.Add(new Aluno(
                idAluno,
                matricula,
                nome,
                dataNascimento,
                email,
                telefone
            ));
        }

        return alunos;
    }
}
