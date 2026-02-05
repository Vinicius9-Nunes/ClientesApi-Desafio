using ClientesApi.DTOs;
using ClientesApi.Models;

namespace ClientesApi.Services;

public interface IClienteService
{
    Task<Cliente> CriarAsync(CriarClienteRequest request);
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> ObterPorIdAsync(string id);
    Task<Cliente?> ObterPorEmailAsync(string email);
}
