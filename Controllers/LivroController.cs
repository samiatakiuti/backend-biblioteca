using Livros.DTOs;
using Livros.Services;
using Microsoft.AspNetCore.Mvc;

namespace LivrosController.Controllers;

[ApiController]
[Route("api/livros")]
public class LivrosController : ControllerBase
{
    private readonly LivroService _service;

    public LivrosController(LivroService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<LivroRespostaDto>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}