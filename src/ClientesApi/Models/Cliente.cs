namespace ClientesApi.Models;

public class Cliente
{
    public string Id { get; protected set; } = string.Empty;
    public string Nome { get; protected set; } = string.Empty;
    public string Email { get; protected set; } = string.Empty;

    public Cliente(string nome, string email)
    {
        if(string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome nao pode ser vazio.", nameof(nome));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email nao pode ser vazio.", nameof(nome));

        Id = Guid.NewGuid().ToString();
        Nome = nome;
        Email = email;
    }
}
