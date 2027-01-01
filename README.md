# Infoeduka

Timski projekt iz kolegija **Projektni razvoj aplikacija (PRA)**  
**Tim 02 — Teo, Antonio i Danijel**

Infoeduka je web aplikacija za upravljanje kolegijima, predavačima, dodjelama i obavijestima. Razvijamo je u C# i ASP.NET Core MVC-u na .NET 11, uz Razor prikaze, EF Core 11 i SQL Server LocalDB.

Na glavnoj grani dostupni su početni MVC projekt, SQL skripta za tablicu kolegija i EF Core konfiguracija. Lokalno su provjereni upis i dohvat kolegija iz baze. Popis i obrazac za dodavanje kolegija su u izradi.

## Preduvjeti

- Visual Studio Community 2026, verzija 18.12 ili novija
- Workload **ASP.NET and web development**
- .NET 11 SDK
- Git ili Git alati u Visual Studiju
- SQL Server Express LocalDB i SQL Server Management Studio (SSMS) za rad s lokalnom bazom

## Kloniranje repozitorija

1. U početnom prozoru Visual Studija odaberite **Clone a repository**.
2. U polje za adresu repozitorija zalijepite `https://github.com/tkanducar/Infoeduka.git`.
3. Odaberite lokalnu mapu i kliknite **Clone**.
4. Otvorite rješenje `Infoeduka.slnx`.

Ako već imate lokalnu kopiju repozitorija, osvježite glavnu granu `master` prije nego otvorite novu granu za svoj zadatak.

## Postavljanje lokalne baze

Svaki član tima priprema svoju lokalnu bazu iz iste SQL skripte.

1. Otvorite **SQL Server Management Studio (SSMS)**.
2. U polje **Server name** upišite `(localdb)\MSSQLLocalDB`.
3. Pod **Authentication** odaberite **Windows Authentication** i kliknite **Connect**.
4. U SSMS-u otvorite skriptu [`Database/001_CreateCourseTable.sql`](Database/001_CreateCourseTable.sql) iz kloniranog repozitorija i pritisnite **F5**. Skripta stvara bazu `Infoeduka` i tablicu `dbo.Course` ako još ne postoje.
5. Kliknite **New Query**, zalijepite upit ispod i pritisnite **F5**.

   ```sql
   SELECT Id, Name
   FROM Infoeduka.dbo.Course;
   ```

Ako u rezultatima vidite stupce **Id** i **Name**, tablica je dostupna. Prazan rezultat je očekivan dok u svoju bazu ne unesete prvi kolegij.

Veza aplikacije na LocalDB postavljena je u `Infoeduka.Web/appsettings.Development.json` pod ključem `ConnectionStrings:Infoeduka`.
### Postavljanje Identity tablica i dodjela kolegija

Nakon kreiranja baze Infoeduka i tablice dbo.Course potrebno je
primijeniti ASP.NET Core Identity migracije.

1. Ako alat dotnet-ef nije instaliran, instalirajte ga naredbom:

   ```powershell
   dotnet tool install --global dotnet-ef --version 11.0.1
   ```

2. U terminalu, iz glavne mape repozitorija, izvršite:

   ```powershell
   dotnet ef database update --project Infoeduka.Web --startup-project Infoeduka.Web --context InfoedukaIdentityDbContext -- --environment Development
   ```

3. U SSMS-u osvježite popis tablica baze Infoeduka i provjerite
   postoje li Identity tablice.

4. Otvorite skriptu `Database/002_CreateCourseLecturerTable.sql`
   u SSMS-u i izvršite je pritiskom na F5.

Skripta kreira tablicu dbo.CourseLecturer za povezivanje predavača
i kolegija vezom više-na-više te sprječava duplicirane dodjele.

Redoslijed postavljanja baze:

1. 001_CreateCourseTable.sql
2. Identity migracije
3. 002_CreateCourseLecturerTable.sql

## Pokretanje aplikacije

1. U Visual Studiju otvorite `Infoeduka.slnx`.
2. Odaberite profil **https** na vrhu prozora.
3. Pritisnite **Ctrl+F5**.
4. Ako Visual Studio pri prvom pokretanju zatraži potvrdu za lokalni ASP.NET Core HTTPS certifikat, potvrdite ga i nastavite.

Kad se u pregledniku otvori stranica **Welcome** na adresi `https://localhost:<port>`, aplikacija je pokrenuta. Broj porta može se razlikovati među računalima. Početnu stranicu možete pokrenuti bez baze, a za rad s kolegijima prvo izvršite SQL skriptu.

## Struktura repozitorija

| Putanja | Sadržaj |
|---|---|
| `Infoeduka.slnx` | Zajedničko Visual Studio rješenje |
| `Infoeduka.Web/` | Web aplikacija u C# i ASP.NET Core MVC-u |
| `Infoeduka.Web/Data/InfoedukaDbContext.cs` | EF Core kontekst za pristup bazi |
| `Infoeduka.Web/Models/Course.cs` | Model kolegija |
| `Database/001_CreateCourseTable.sql` | Skripta za bazu `Infoeduka` i tablicu `dbo.Course` |

## Timski rad

Zadatke, korisničke priče i testne slučajeve pratimo u **Azure Boardsu**, u projektu **PRA-Tim02**. Kod i pull requestove vodimo na GitHubu.

1. Otvorite svoj zadatak u Azure Boardsu i provjerite što treba napraviti.
2. Osvježite lokalni `master` i otvorite zasebnu granu za zadatak.
3. Napravite izmjene i provjerite build te dio aplikacije koji ste mijenjali.
4. Pošaljite granu na GitHub i otvorite pull request prema `masteru`. U opisu navedite Azure zadatak, što ste promijenili i što ste provjerili.
5. Zatražite pregled od drugog člana tima prije spajanja.

Za razvoj i demonstraciju koristimo izmišljene podatke. Lozinke, tokene i lokalne datoteke baze držimo izvan javnog repozitorija.