namespace TaskManager.Api.Security;

/// <summary>
/// Configuração do JWT carregada de appsettings / variáveis de ambiente.
/// O segredo deve ter tamanho suficiente para HS256 (ex.: 32+ caracteres).
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}
