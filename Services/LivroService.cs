using Livros.DTOs;
using Livros.Model;
using Livros.Repositories;

namespace Livros.Services;

public class LivroService
{
    private readonly LivroRepository _repository;

    public LivroService(LivroRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<LivroRespostaDto>> ListarAtivosAsync()
    {
        List<Livro> livros =
            await _repository.ListarAtivosAsync();

        List<LivroRespostaDto> livrosDto =
            new List<LivroRespostaDto>();

        foreach (Livro livro in livros)
        {
            LivroRespostaDto livroDto =
                LivroRespostaDto.DeLivro(livro);

            livrosDto.Add(livroDto);
        }

        return livrosDto;
    }
  }
