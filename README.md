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

#Lokale Identity-rollen
    Bij het starten van de API maakt IdentitySeeder automatisch de rollen Gast, Editor en Admin aan.

    Iedere gebruiker die zich registreert via:

    POST /api/auth/register krijgt automatisch de rol Gast.

    Voor deze opdracht worden Editor en Admin alleen lokaal toegekend. Registreer eerst de testgebruikers en voeg daarna in de lokale PortfolioDb-database een koppeling toe in AspNetUserRoles.

    Na een rolwijziging moet de gebruiker uitloggen en opnieuw inloggen, omdat de bestaande authenticatiecookie nog de oude rolclaims bevat.