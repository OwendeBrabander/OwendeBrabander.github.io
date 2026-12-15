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


# Opdracht 5: React-frontend
 
Voor opdracht 5 heb ik mijn bestaande ASP.NET Core Web API
gekoppeld aan een nieuwe React-frontend.
 
De frontend is gebouwd met React en Vite en gebruikt React Router
voor navigatie tussen de verschillende pagina's.
 
Projecten en blogposts worden via HTTP-requests opgehaald uit
mijn eigen ASP.NET Core API. De API gebruikt Entity Framework Core
om gegevens uit SQL Server op te halen en op te slaan.
 
De frontend bevat daarnaast registratie, login, logout en
beheerfunctionaliteit voor gebruikers met de rol Editor of Admin.

## Projectstructuur
 
De repository bevat drie belangrijke onderdelen:
 
- `frontend/`: React-applicatie met Vite.
- `backend/`: ASP.NET Core Web API.
- `tests/`: xUnit-integratietests.
 
### Frontend
 
De React-app is georganiseerd in verschillende mappen:
 
- `components/`: herbruikbare interfaceonderdelen.
- `pages/`: pagina's die via React Router bereikbaar zijn.
- `api/`: functies voor HTTP-requests.
- `context/`: gedeelde authenticatiestatus.
- `hooks/`: herbruikbare React-hooks.
 
### Backend
 
De backend gebruikt een lagenstructuur:
 
- Controllers voor HTTP-afhandeling.
- Services voor applicatielogica.
- DTO's voor gegevensuitwisseling.
- Entities voor databaseobjecten.
- PortfolioDbContext voor EF Core-datatoegang.
 
 ## Applicatie lokaal starten
  
 Voor het lokaal uitvoeren van de applicatie zijn nodig:
  
 - .NET 10 SDK
 - Node.js en npm
 - SQL Server Express LocalDB
 - EF Core CLI-tool
  
 ### 1. Database controleren
  
 Controleer of LocalDB beschikbaar is:
  
 ```powershell
 sqllocaldb info
 ```
  
 De instance `MSSQLLocalDB` moet aanwezig zijn.
  
 ### 2. Database aanmaken of bijwerken
  
 Open een terminal in de repositoryroot:
  
 ```powershell
 cd backend
 dotnet ef database update
 ```
  
 Hiermee worden de EF Core-migraties toegepast.
  
 ### 3. Backend starten
  
 Voer vanuit `backend` uit:
  
 ```powershell
 dotnet run --launch-profile https
 ```
  
 De API wordt gestart op het HTTPS-adres dat in de terminal verschijnt.
  
 Swagger UI is bereikbaar via `/swagger`.
  
 ### 4. Frontend starten
  
 Open een tweede terminal.
  
 Ga vanuit de repositoryroot naar:
  
 ```powershell
 cd frontend
 ```
  
 Installeer indien nodig de npm-pakketten:
  
 ```powershell
 npm.cmd install
 ```
  
 Start de React-ontwikkelserver:
  
 ```powershell
 npm.cmd run dev
 ```
  
 Open het lokale adres dat Vite toont.
  
 ### 5. Lokale API-koppeling
  
 In `frontend/vite.config.js` staat een proxyconfiguratie.
  
 Requests die beginnen met `/api` worden doorgestuurd naar
 het HTTPS-adres van de ASP.NET Core-backend.
  
 De poort in `vite.config.js` moet overeenkomen met de poort
 waarop de backend draait.

 ## Gebruikersrollen in React
  
 De applicatie gebruikt drie rollen:
  
 - Gast
 - Editor
 - Admin
  
 Iedere bezoeker mag projecten en blogposts bekijken.
  
 Een nieuwe gebruiker krijgt bij registratie automatisch de rol Gast.
  
 Editor en Admin mogen projecten en blogposts toevoegen, wijzigen
 en verwijderen.
  
 React controleert de rollen om de juiste beheerknoppen te tonen.
  
 De daadwerkelijke autorisatie wordt uitgevoerd door de backend
 met de CanWrite-policy.
  
 Na een rolwijziging moet de gebruiker opnieuw inloggen,
 zodat Identity de actuele rollen in de authenticatiecookie opneemt.

 ## Cookie-authenticatie en beveiliging
  
 De React-app gebruikt ASP.NET Core Identity voor authenticatie.
  
 Bij een succesvolle login geeft de API een authenticatiecookie terug.
 De browser bewaart deze cookie en stuurt deze bij volgende
 requests automatisch mee.
  
 De cookie is ingesteld met HttpOnly, Secure en SameSite=Lax.
  
 React bewaart geen wachtwoorden of authenticatiecookies in localStorage.
  
 Na het vernieuwen van de pagina vraagt AuthProvider via
 GET /api/auth/me opnieuw de huidige gebruiker en rollen op.
  
 ### CSRF
  
 Cookie-authenticatie vraagt aandacht voor Cross-Site Request Forgery.
  
 Bij CSRF probeert een andere website ongewenste requests uit te
 voeren via de browser van een ingelogde gebruiker.
  
 De huidige applicatie gebruikt een lokale Vite-proxy,
 HTTPS en cookie-instellingen zoals SameSite=Lax.
  
 Deze instellingen vormen nog geen volledige CSRF-beveiliging.
  
 Voor een latere deployment moet aanvullende antiforgery-bescherming
 worden geïmplementeerd en getest voor schrijfacties.
  
 Ook moeten de productie-instellingen voor cookies, HTTPS,
 CORS en de frontend- en backenddomeinen worden gecontroleerd.

 ## Frontend bouwen
  
 Ga naar de frontendmap:
  
 ```powershell
 cd frontend
 ```
  
 Voer uit:
  
 ```powershell
 npm.cmd run build
 ```
  
 Vite maakt de productiebuild in de map `dist`.
  
 ## Backendtests uitvoeren
  
 Voer vanuit de repositoryroot uit:
  
 ```powershell
 dotnet test .\tests\PortfolioApi.Tests\PortfolioApi.Tests.csproj
 ```
  
 De tests controleren onder andere:
  
 - CRUD voor projecten.
 - CRUD voor blogposts.
 - Registratie.
 - Login.
 - Cookie-authenticatie.
 - Autorisatie voor Gast, Editor en Admin.
 - HTTP-statuscodes zoals 200, 201, 204, 401, 403 en 404.
  
 De tests gebruiken WebApplicationFactory en een afzonderlijke
 SQL Server LocalDB-testdatabase.