using Alunos.DTOs;
using Alunos.Services;
using Microsoft.AspNetCore.Mvc;


namespace AlunosController.Controllers;

[ApiController]
[Route("api/alunos")]
public class AlunosController : ControllerBase
{
    private readonly AlunoService _service;

    public AlunosController(AlunoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AlunoRespostaDto>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}