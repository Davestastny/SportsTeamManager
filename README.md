# UTB.SportTeam – Správa sportovního týmu

Vícevrstvá ASP.NET Core MVC aplikace (.NET 10, EF Core 10, MySQL přes MySql.EntityFrameworkCore).

## Vrstvy

| Projekt | Obsah |
|---|---|
| `UTB.SportTeam.Domain` | Entity (`Team`, `Player`, `Training`, `TrainingAttendance`, `Match`, `PlayerMatchStat`), enumy, `IEntity<TKey>`, rozhraní repozitářů, vlastní validační atribut `MinimumAge`, názvy rolí |
| `UTB.SportTeam.Infrastructure` | `SportTeamDbContext` (Identity), Fluent API konfigurace vazeb, seed data, generický `Repository<T, TKey>`, migrace, Identity (`User`, `Role`) a služby nad Identity (`AccountIdentityService`, `UserIdentityService`) |
| `UTB.SportTeam.Application` | Rozhraní a implementace aplikačních služeb (`ITeamService`, `IPlayerService`, `ITrainingService`, `IMatchService`, `IFileUploadService` …) a ViewModely/DTO |
| `UTB.SportTeam.Web` | ASP.NET Core MVC: `Program.cs` (konfigurace), klientské controllery, Area `Admin`, views |
| `UTB.SportTeam.Tests` | Unit testy (xUnit + Moq) pro `PlayerController` v administraci |

Závislosti: Web → Application, Infrastructure (jen konfigurace v `Program.cs`), Domain; Infrastructure → Application, Domain; Application → Domain.

## Role a testovací účty

| Účet | Heslo | Role | Co může |
|---|---|---|---|
| `admin` | `Admin123!` | Admin | vše, včetně správy uživatelů a rolí |
| `trener` | `Trener123!` | Trener | týmy, hráči, tréninky, docházka, zápasy, statistiky (ne uživatelé) |
| `hrac` | `Hrac123!` | Hrac | přehled týmů a plánu, vlastní statistiky (propojen s hráčem Martin Kučera) |

Nově registrovaný uživatel dostane roli Hráč, propojení s hráčem nastaví admin ve správě uživatelů.

## Funkce

- Registrace, přihlášení a odhlášení (ASP.NET Core Identity).
- Area `Admin`: správa týmů, hráčů (vč. fotky), tréninků s docházkou, zápasů se statistikami hráčů a uživatelů (admin nemůže měnit hash hesla).
- Klientská část: dashboard po přihlášení, přehled týmů, detail týmu (plán, výsledky, soupiska, statistiky hráčů), rozpis a výsledky zápasů, profil hráče.
- Hráč: „Moje tréninky“ (sám potvrdí účast nebo se omluví s důvodem) a „Moje statistiky“.
- Validace: serverová (Data Annotations, vlastní atribut `MinimumAge`, kontroly ve službách) i klientská (jQuery Validation).
- Logování přes Serilog do konzole a do `UTB.SportTeam.Web/Logs/`.

## Spuštění

1. Zkontrolujte connection string v `UTB.SportTeam.Web/appsettings.json`
   (výchozí: `server=localhost;database=UTB.SportTeam;user=root;password=rootroot`).
2. Ve Visual Studiu nastavte `UTB.SportTeam.Web` jako Startup Project.
3. Otevřete **Package Manager Console** (Konzola správce balíčků), jako *Default project* vyberte
   `UTB.SportTeam.Infrastructure` a spusťte:

   ```
   Update-Database
   ```

   Vytvoří se databáze `UTB.SportTeam` s tabulkami aplikace i Identity a ukázkovými daty (3 týmy, 19 hráčů, 9 tréninků, 9 zápasů, 3 uživatelé).
4. Spusťte aplikaci (F5).

Přes .NET CLI (ze složky solution):

```
dotnet tool install --global dotnet-ef --version "10.*"
dotnet ef database update --project UTB.SportTeam.Infrastructure --startup-project UTB.SportTeam.Web
```

## Nová migrace po změně entit

```
Add-Migration NazevMigrace
Update-Database
```

## Testy

```
dotnet test
```
