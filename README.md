# Cambridge Code Management System

Zajednički završni projekat kursa C# programiranja. Aplikacija omogućava evidenciju polaznika, kurseva, upisa i ocena centra za IT edukaciju.

## Tehnologije

- C# i Windows Forms (.NET Framework 4.7.2)
- Visual Studio, ADO.NET (`System.Data.SqlClient`, `DataSet`, `SqlDataAdapter`)
- Microsoft SQL Server Express i SQL Server Management Studio (SSMS)
- Git i GitHub

## Pokretanje projekta

1. Prihvati poziv za saradnju i kloniraj privatni repozitorijum u svoj radni direktorijum.
2. Proveri da imaš Visual Studio sa komponentom .NET desktop development i .NET Framework 4.7.2 targeting/developer pack, kao i lokalnu instancu SQL Servera `SQLEXPRESS` kojoj tvoj Windows nalog ima pristup.
3. U SSMS poveži se na `.\SQLEXPRESS`. Ako baza `CMT` ne postoji, kreiraj praznu bazu naredbom `CREATE DATABASE CMT;` iz konteksta `master` ili preko New Database. Ne briši postojeću bazu.
4. Samo nad praznom razvojnom bazom CMT izvrši `Database/CMTDatabase.sql` (kreira tabele i početne podatke). Ako CMT već sadrži odgovarajuće tabele, preskoči ovu skriptu. Ako baza nije odgovarajuća, obrati se nastavniku.
5. Izvrši `Database/TestPodaci.sql` za sedam namenskih testnih polaznika. Skripta resetuje njihove upise, ne i celu bazu. Ne menjaj njihova imena i prezimena ako želiš ponovljiv reset.
6. Otvori `CambridgeCode-Managment-Sistem.sln`, proveri da je `CambridgeCode` startup projekat i izvrši Build → Rebuild Solution, zatim F5.

Zajednički `CambridgeCode/App.config` koristi Windows autentifikaciju:

```xml
<add name="CMTConnection"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=CMT;Integrated Security=True;"
     providerName="System.Data.SqlClient" />
```

Na početnoj strani sveže baze posle obe skripte očekujemo 19 polaznika, 4 kursa i 7 predavača (22 upisa, od toga 4 sa ocenom 1 i 2 neocenjena). Na ranije korišćenoj bazi brojevi se mogu razlikovati.

SQL skripta u repozitorijumu koristi izmišljene oznake za početne polaznike, predavače i škole. Ne unositi stvarne lične podatke u razvojnu bazu ili GitHub.

## Moduli i radne grane

| Modul | Forma | Grana |
|---|---|---|
| 01 Pregled polaznika | FrmPregledPolaznika | feature/pregled-polaznika |
| 02 Dodavanje polaznika | FrmDodavanjePolaznika | feature/dodavanje-polaznika |
| 03 Izmena polaznika | FrmIzmenaPolaznika | feature/izmena-polaznika |
| 04 Kursevi i upis | FrmKursevi | feature/kursevi |
| 05 Evidencija ocena | FrmOcene | feature/ocene |
| 06 Prebacivanje na niži kurs | FrmPrebacivanje | feature/prebacivanje |
| 07 Ispis sa kursa | FrmIspisPolaznika | feature/ispis-polaznika |

## Pravila timskog rada

- Nastavnik je Project Manager, Tech Lead, Repository Owner i Code Reviewer; u simulaciji predstavlja i klijenta.
- Svaki učenik je Software Developer i radi samo u svojoj feature grani, na tri fajla dodeljene forme (`.cs`, `.Designer.cs`, `.resx`).
- Zajedničke fajlove, uključujući `.csproj`, `.sln`, `App.config`, `FrmMain`, `Data`, `Models` i SQL skripte, ne menjati bez dogovora sa nastavnikom.
- Svaki učenik ima sopstvenu lokalnu razvojnu bazu. GitHub prenosi kod i SQL skripte, ne aktivne baze.
- Pre rada osveži lokalni `main`, zatim kreiraj ili pređi na svoju granu. Ako je potrebno, uključi izmene iz `main` u svoju granu uz dogovor sa nastavnikom.
- Commit poruke treba da opišu konkretnu izmenu; proveri Git Changes pre Commit i Push.
- Ne šalji izmene direktno u `main`, ne koristi force push i ne spajaj tuđe grane bez odobrenja.
- Pull Request: base `main`, compare sopstvena feature grana; navedi stvarni Issue broj i samo izvršene testove. Nastavnik pregleda, testira i spaja PR.
- Konflikte rešavati sa nastavnikom, posebno u Designer fajlovima; posle rešavanja obavezno Build i test.

## Zajednička arhitektura

```text
CambridgeCode-Managment-Sistem.sln
Database/
  CMTDatabase.sql
  TestPodaci.sql
CambridgeCode/
  CambridgeCode.csproj
  App.config
  Program.cs
  Data/
    DatabaseConnection.cs
    KontrolnaTablaPodaci.cs
  Models/
    Polaznik.cs
  Forms/
    FrmMain.cs
    (sedam učeničkih formi sa Designer i resx fajlovima)
README.md
.gitignore
.github/pull_request_template.md
```

Koristiti `DatabaseConnection.GetConnection()` i parametrizovane SQL naredbe. Upisi se identifikuju parom `polaznikId` i `kursId`; SQL NULL se u DataRow predstavlja kao `DBNull.Value`.

## Završetak modula

Modul je spreman kada se projekat kompajlira, forma se otvara iz menija, funkcionalni testovi iz Issue-a prolaze i nastavnik odobri Pull Request. Nakon integracije ceo tim testira zajedničku aplikaciju nad posebnom demonstracionom bazom.
