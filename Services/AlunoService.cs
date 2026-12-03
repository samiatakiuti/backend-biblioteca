using Alunos.DTOs;
using Alunos.Model;
using Alunos.Repositories;

namespace Alunos.Services;

public class AlunoService
{
    private readonly AlunoRepository _repository;

    public AlunoService(AlunoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AlunoRespostaDto>> ListarAtivosAsync()
    {
        List<Aluno> alunos =
            await _repository.ListarAtivosAsync();

        List<AlunoRespostaDto> alunosDto =
            new List<AlunoRespostaDto>();

        foreach (Aluno aluno in alunos)
        {
            AlunoRespostaDto alunoDto =
                AlunoRespostaDto.DeAluno(aluno);

            alunosDto.Add(alunoDto);
        }

        return alunosDto;
    }
  }
