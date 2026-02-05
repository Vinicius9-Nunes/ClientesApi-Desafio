namespace ClientesApi.DTOs;

public class ErrorResponse
{
    public int StatusCode { get; protected set; }
    public string Mensagem { get; protected set; } = string.Empty;
    public IEnumerable<string>? Erros { get; protected set; }

    public ErrorResponse(int statusCode, string mensagem, IEnumerable<string>? erros = null)
    {
        StatusCode = statusCode;
        Mensagem = mensagem;
        Erros = erros;
    }

    public ErrorResponse(int statusCode, string mensagem)
    {
        StatusCode = statusCode;
        Mensagem = mensagem;
    }
}
