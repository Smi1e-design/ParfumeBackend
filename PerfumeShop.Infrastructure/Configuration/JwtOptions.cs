namespace PerfumeShop.Infrastructure.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "PerfumeShop";
    public string Audience { get; set; } = "PerfumeShop.Clients";
    public string SecretKey { get; set; } = "ChangeThisSuperSecretKeyForProduction123456789";
    public int AccessTokenMinutes { get; set; } = 120;
    public int RefreshTokenDays { get; set; } = 14;
}
