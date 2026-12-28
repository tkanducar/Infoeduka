# Infoeduka

Timski projekt iz kolegija **Projektni razvoj aplikacija (PRA)** — **Tim 02**.

Infoeduka je web aplikacija za upravljanje kolegijima, predavačima i obavijestima. Trenutno je dostupan početni MVC projekt i provjereno je njegovo lokalno pokretanje. Povezivanje s bazom, prijava i funkcionalnosti aplikacije slijede u nastavku razvoja.

## Preduvjeti

- Visual Studio Community 2026, verzija 18.12 ili novija
- Workload **ASP.NET and web development**
- .NET 11 SDK

## Kloniranje i pokretanje

1. U početnom prozoru Visual Studija odaberite **Clone a repository**.
2. U polje za adresu repozitorija zalijepite `https://github.com/tkanducar/Infoeduka.git` i kliknite **Clone**.
3. Otvorite rješenje `Infoeduka.slnx`.
4. Na vrhu Visual Studija odaberite profil **https** i pritisnite **Ctrl+F5**.
5. Ako Visual Studio pri prvom pokretanju zatraži potvrdu za lokalni ASP.NET Core HTTPS certifikat, potvrdite ga i nastavite.

Kad se u pregledniku otvori početna stranica **Welcome** na adresi `https://localhost:<port>`, aplikacija radi. Broj porta može se razlikovati među računalima. Za pokretanje trenutne verzije nije potrebna baza podataka.

## Struktura projekta

- `Infoeduka.slnx` — zajedničko Visual Studio rješenje.
- `Infoeduka.Web/` — web aplikacija u C# i ASP.NET Core MVC-u na .NET 11.

## Timski rad

Kod je na GitHubu, a zadatke i testne slučajeve pratimo u Azure Boardsu, u projektu **PRA-Tim02**. Za svaki zadatak otvorite zasebnu Git granu i po završetku napravite pull request.
