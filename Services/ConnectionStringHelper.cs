using Npgsql;

namespace PainelBotecos.Services;

/// <summary>
/// Aceita a string do Neon em qualquer formato:
///  - URI:  postgresql://usuario:senha@host/banco?sslmode=require
///  - Npgsql: Host=...;Database=...;Username=...;Password=...;SSL Mode=Require
/// Também lê a variável de ambiente DATABASE_URL (padrão de Render, Railway, Heroku etc.).
/// </summary>
public static class ConnectionStringHelper
{
    public static string Resolve(IConfiguration cfg)
    {
        var raw = cfg["DATABASE_URL"];
        if (string.IsNullOrWhiteSpace(raw)) raw = cfg.GetConnectionString("Default");

        if (string.IsNullOrWhiteSpace(raw))
            throw new InvalidOperationException(
                "Connection string não configurada. Defina ConnectionStrings:Default (user-secrets) " +
                "ou a variável de ambiente DATABASE_URL. Veja o PASSO-A-PASSO-NEON.md.");

        raw = raw.Trim().Trim('\'', '"');

        if (raw.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
            raw.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            var uri = new Uri(raw);
            var info = uri.UserInfo.Split(':', 2);
            var b = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.Port > 0 ? uri.Port : 5432,
                Database = uri.AbsolutePath.TrimStart('/'),
                Username = Uri.UnescapeDataString(info[0]),
                Password = info.Length > 1 ? Uri.UnescapeDataString(info[1]) : null,
                SslMode = SslMode.Require,
            };
            return b.ConnectionString;
        }

        return raw;
    }
}
