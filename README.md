# CasinoPlatform

Webová aplikace online kasina (virtuální kredity) – ASP.NET Core MVC (.NET 10), EF Core Code-First, MySQL, ASP.NET Identity.

Hry dle diagramů: **Coin Flip**, **Kolo štěstí**, **Kostky (1–100)**, **Miny**.

## Architektura (vrstvy)

```
src/
├─ CasinoPlatform.Domain          – Domain: entity, enumy, herní pravidla, výjimky, rozhraní repozitářů
├─ CasinoPlatform.Application     – Application: služby (business logika), DTO, vlastní validační atributy
├─ CasinoPlatform.Infrastructure  – Infrastructure: DbContext (Identity), konfigurace entit, migrace,
│                                   repozitáře + UnitOfWork, IdentityService, RNG, seed
└─ CasinoPlatform.Web             – Presentation: MVC controllery, views, Area "Admin", ViewModely
```

Závislosti: `Web → Application → Domain`, `Infrastructure → Application, Domain`.
Web referencuje Infrastructure **jen kvůli konfiguraci** (`AddInfrastructure()` a `DbSeeder` v `Program.cs`).
Controllery používají výhradně rozhraní služeb z Application (žádný `DbContext`, žádné SQL).

### Entity (Domain)

| Entita | Popis | Vazby (FK) |
|---|---|---|
| `User` (dědí `IdentityUser<Guid>`) | hráč, zůstatek, datum registrace | – |
| `Game` | katalog her + konfigurace (min/max sázka, výhoda kasina, aktivní) | – |
| `GameLog` | záznam odehrané hry | `UserId → User`, `GameId → Game` |
| `ActiveGame` | rozehraná stavová hra (Miny), stav jako JSON | `UserId → User`, `GameId → Game` |
| `WalletTransaction` | pohyb na účtu (sázka, výhra, bonus, promo, úprava adminem) | `UserId → User`, `GameLogId → GameLog` |
| `PromoCode` | propagační kód | – |
| `PromoCodeRedemption` | uplatnění kódu hráčem | `PromoCodeId → PromoCode`, `UserId → User` |
| `CasinoSettings` | globální nastavení (uvítací bonus, registrace, údržba) | – |

### Role

| Role | Oprávnění |
|---|---|
| **Admin** | vše: uživatelé (editace jména, e-mailu, zůstatku, role, blokace – **ne hesla**), nastavení aplikace, mazání záznamů + vše co Manager |
| **Manager** | hry (limity, výhoda kasina, zapnutí/vypnutí), promo kódy (CRUD), historie her a transakce všech hráčů |
| **Customer** | hraje hry, vidí jen svou historii a transakce, uplatňuje promo kódy |

### Validace

- serverová: DataAnnotations na DTO, `IValidatableObject` (`GameEditDto`), business pravidla v doménových/aplikačních službách
- klientská: jQuery Validate (unobtrusive)
- **vlastní validační atributy**: `MaxDecimalPlacesAttribute` a `FutureDateAttribute`
  (`Application/Validation`), včetně klientské části (`Web/Validation/*Adapter.cs` + `wwwroot/js/validation.js`)

## Spuštění

1. MySQL 8 (např. Docker):

   ```bash
   docker run -d --name casino-mysql -p 3306:3306 -e MYSQL_ROOT_PASSWORD=VaseHeslo123! mysql:8.0
   ```

   Connection string je v `src/CasinoPlatform.Web/appsettings.json` (`ConnectionStrings:DefaultConnection`).
   Vlastní lokální nastavení (např. jiný port/heslo k MySQL) si každý může dát do
   `src/CasinoPlatform.Web/appsettings.Development.local.json` – soubor je v `.gitignore` a přepíše hodnoty z `appsettings.json`.

2. Spuštění aplikace – migrace se aplikují a výchozí data založí automaticky při startu:

   ```bash
   dotnet run --project src/CasinoPlatform.Web
   ```

   Aplikace poběží na http://localhost:5180.

### Výchozí účty (seed)

| Uživatel | Heslo | Role |
|---|---|---|
| `admin` | `Admin123!` | Admin |
| `manager` | `Manager123!` | Manager |
| `hrac` | `Hrac123!` | Customer |

## Migrace

```bash
dotnet tool install --global dotnet-ef --version 9.0.23
dotnet ef migrations add <Nazev> --project src/CasinoPlatform.Infrastructure --startup-project src/CasinoPlatform.Web --output-dir Data/Migrations
dotnet ef database update --project src/CasinoPlatform.Infrastructure --startup-project src/CasinoPlatform.Web
```

Package Manager Console:

```powershell
Add-Migration <Nazev> -Project CasinoPlatform.Infrastructure -StartupProject CasinoPlatform.Web -OutputDir Data/Migrations
Update-Database -Project CasinoPlatform.Infrastructure -StartupProject CasinoPlatform.Web
```

> Pozn.: Pomelo (MySQL provider) zatím nemá verzi pro EF Core 10, proto se používá EF Core 9.0.x, který na .NET 10 běží bez problémů.
