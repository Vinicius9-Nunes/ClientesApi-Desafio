using ClientesApi.Data;
using ClientesApi.DTOs;
using ClientesApi.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ClientesApi.Services;

public class ClienteService(AppDbContext context, IValidator<CriarClienteRequest> validator) : IClienteService
{
    private readonly AppDbContext _context = context;
    private readonly IValidator<CriarClienteRequest> _validator = validator;

    public async Task<Cliente> CriarAsync(CriarClienteRequest request)
    {
        await _validator.ValidateAndThrowAsync(request);

        var emailExiste = await _context.Clientes.AnyAsync(c => c.Email == request.Email);

        if (emailExiste)
            throw new InvalidOperationException("Ja existe um cliente cadastrado com este email.");

        var cliente = new Cliente(request.Nome, request.Email);

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return cliente;
    }

    public async Task<Cliente?> ObterPorIdAsync(string id) => await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id.Equals(id));

    public async Task<Cliente?> ObterPorEmailAsync(string email) => await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Email.Equals(email));

    public async Task<List<Cliente>> ListarAsync() => await _context.Clientes.AsNoTracking().ToListAsync();
}
