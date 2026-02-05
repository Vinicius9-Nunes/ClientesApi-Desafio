using ClientesApi.DTOs;
using ClientesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientesApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientesController(IClienteService service) : ControllerBase
{
    private readonly IClienteService _service = service;

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarClienteRequest request)
    {
        var cliente = await _service.CriarAsync(request);
        return Created(string.Empty, cliente);
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var clientes = await _service.ListarAsync();
        return clientes is not null and { Count: > 0 } ? Ok(clientes) : NoContent();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(string id)
    {
        var cliente = await _service.ObterPorIdAsync(id);

        if (cliente is null)
            return NotFound(new { statusCode = 404, mensagem = "Cliente não encontrado." });

        return Ok(cliente);
    }

    [HttpGet("email/{email}")]
    public async Task<IActionResult> ObterPorEmail(string email)
    {
        var cliente = await _service.ObterPorEmailAsync(email);

        if (cliente is null)
            return NotFound(new { statusCode = 404, mensagem = "Cliente não encontrado." });

        return Ok(cliente);
    }
}
