#Vereisten
    Ik heb .NET versie 10 gebruikt.
    Als SQL database gebruik ik SQL Server Express LocalDB.

#API-stijl en codestructuur
    Ik heb een controller api stijl gebruikt en in een lagenstructuur de code ingedeeld.
        -Controllers voor HTTP-afhandeling.
        -Services voor applicatielogica en DTO-mapping.
        -Data voor PortfolioDbContext.
        -Entities voor het databaseschema.
        -DTOs voor request- en responsegegevens.

#Database configuratie
    De connectie string om de SQL Server LocalDB te kunnen gebruiken is: 
    Server=(localdb)\MSSQLLocalDB;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True;

    En om de database aan te maken doe ik vanuit de terminal cd backend en dan dotnet ef database update.

#Applicatie starten
    via terminal:
    cd backend

    en dan om de api te starten met https adress:
    dotnet run --launch-profile https

    dan neem je de listening to https link over in browser en voor swagger gebruiken zet je erachter /swagger

#Tests uitvoeren
De API hoeft niet apart gestart te worden.

Voer vanuit de hoofdmap van de repository uit:
dotnet test .\tests\PortfolioApi.Tests\PortfolioApi.Tests.csproj

Of voer alle projecten in de solution uit:
dotnet test Portfolio.sln

Als de solution Portfolio.slnx heet:
dotnet test Portfolio.slnx

#De tests controleren onder andere:
    publieke GET-routes;
    401 Unauthorized zonder login;
    403 Forbidden voor Gast;
    toegestane schrijfactie voor Editor;
    toegestane schrijfactie voor Admin;
    succesvolle registratie;
    automatische Gast-rol;
    dubbele registratie;
    succesvolle login;
    authenticatiecookie;
    login met verkeerd wachtwoord;
    huidige gebruiker via /api/auth/me;
    logout;
    volledige CRUD-cyclus voor Project;
    volledige CRUD-cyclus voor Blogpost.

#Lokale Identity-rollen
    Bij het starten van de API maakt IdentitySeeder automatisch de rollen Gast, Editor en Admin aan.

    Iedere gebruiker die zich registreert via:

    POST /api/auth/register krijgt automatisch de rol Gast.

    Voor deze opdracht worden Editor en Admin alleen lokaal toegekend. Registreer eerst de testgebruikers en voeg daarna in de lokale PortfolioDb-database een koppeling toe in AspNetUserRoles.

    Na een rolwijziging moet de gebruiker uitloggen en opnieuw inloggen, omdat de bestaande authenticatiecookie nog de oude rolclaims bevat.

#ASP.NET Core Identity
 
ASP.NET Core Identity wordt gebruikt voor:
 
- gebruikersregistratie;
- veilige wachtwoordhashing;
- inloggen;
- cookies;
- uitloggen;
- gebruikersrollen;
- autorisatie.
 
Wachtwoorden worden niet als gewone tekst in de database opgeslagen. Identity verwerkt en hasht de wachtwoorden via `UserManager`.
 
#Beschikbare rollen
 
Bij het starten van de API maakt `IdentitySeeder` automatisch de volgende rollen aan:
 
- Gast
- Editor
- Admin
 
De seeder controleert eerst of een rol al bestaat. Daardoor worden geen dubbele rollen aangemaakt wanneer de API opnieuw wordt gestart.
 
#Registratie
 
Nieuwe gebruikers kunnen zich registreren via:
 
```http
POST /api/auth/register
```
 
Voorbeeld van een requestbody:
 
```json
{
  "email": "lokaal-testadres@example.com",
  "password": "vul-lokaal-een-geldig-wachtwoord-in"
}
```
 
Iedere nieuwe gebruiker krijgt automatisch de rol:
 
```text
Gast
```
 
De client kan tijdens registratie niet zelf de rol Editor of Admin kiezen.
 
Gebruik alleen zelfgekozen lokale testgegevens. Zet gebruikte wachtwoorden niet in documentatie, screenshots of Git.
 
#Login
 
Inloggen gebeurt via:
 
```http
POST /api/auth/login
```
 
Bij een geldige login geeft de API een authenticatiecookie terug.
 
De cookie heeft de naam:
 
```text
