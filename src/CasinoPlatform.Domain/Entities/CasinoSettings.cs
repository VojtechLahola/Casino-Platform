namespace CasinoPlatform.Domain.Entities;

/// <summary>
/// Globální nastavení aplikace (jediný řádek). Smí měnit pouze administrátor.
/// </summary>
public class CasinoSettings
{
    public int Id { get; set; }

    public string CasinoName { get; set; } = "Casino Platform";

    /// <summary>Uvítací kredit připsaný po registraci.</summary>
    public decimal WelcomeBonus { get; set; } = 1000m;

    public bool RegistrationEnabled { get; set; } = true;

    /// <summary>Pokud je zapnuto, hry jsou dočasně nedostupné.</summary>
    public bool MaintenanceMode { get; set; }
}
