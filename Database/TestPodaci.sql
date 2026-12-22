/*
    Cambridge Code Management System - TestPodaci.sql
    Nastavna vezba: sedam modula, baza CMT.

    Preduslov: lokalna RAZVOJNA kopija baze CMT, sa tabelama iz CMTDatabase.sql.
    Ova skripta ne brise postojece polaznike niti menja upise obicnih polaznika.
    Ponovno izvrsavanje vraca razred, skolu i SVE upise samo sedam
    namenskih testnih polaznika (prepoznatih po tacnom imenu i prezimenu).
    Ne menjati njihova imena/prezimena pri testiranju izmene; testirati razred.
    Ako su imena/prezimena promenjena, skripta ih ne moze prepoznati.
    Ne izvrsavati nad produkcionom ili zajednickom bazom.
*/
USE [CMT];
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'CMT'
    THROW 51000, N'Ova skripta je namenjena razvojnoj bazi CMT.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Provera hijerarhije kurseva iz originalne skripte.
    IF (SELECT COUNT(*) FROM dbo.kurs WHERE
           (kursId = 1 AND naziv = N'OOP C#') OR
           (kursId = 2 AND naziv = N'C osnovni A') OR
           (kursId = 3 AND naziv = N'C osnovni B') OR
           (kursId = 4 AND naziv = N'C napredni B')) <> 4
        THROW 51001, N'Kursevi 1-4 ne odgovaraju ocekivanoj strukturi CMT baze.', 1;

    -- 2. Definisanje sedam izmisljenih testnih polaznika.
    DECLARE @TestPolaznici TABLE (
        oznaka int PRIMARY KEY,
        ime nvarchar(100) NOT NULL,
        prezime nvarchar(100) NOT NULL,
        razred nvarchar(50) NULL
    );

    INSERT INTO @TestPolaznici (oznaka, ime, prezime, razred)
    VALUES
        (1, N'Ana',    N'TEST_CMT_01', N'3'),
        (2, N'Marko',  N'TEST_CMT_02', N'4'),
        (3, N'Nikola', N'TEST_CMT_03', N'3'),
        (4, N'Jelena', N'TEST_CMT_04', N'fakultet'),
        (5, N'Milica', N'TEST_CMT_05', N'2'),
        (6, N'Luka',   N'TEST_CMT_06', N'1'),
        (7, N'Stefan', N'TEST_CMT_07', NULL);

    -- Prekid ako postoje duplikati testnih prezimena ili izmenjeno ime.
    IF EXISTS (
        SELECT t.oznaka
        FROM @TestPolaznici t
        JOIN dbo.polaznik p ON p.prezime = t.prezime
        GROUP BY t.oznaka, t.ime
        HAVING COUNT(*) > 1 OR SUM(CASE WHEN p.ime <> t.ime THEN 1 ELSE 0 END) > 0
    )
        THROW 51002, N'Testni polaznici imaju duplikat ili izmenjeno ime. Proverite ih pre resetovanja.', 1;

    -- Dodavanje samo onih testnih polaznika koji jos ne postoje.
    INSERT INTO dbo.polaznik (ime, prezime, razred, skolaId)
    SELECT t.ime, t.prezime, t.razred, NULL
    FROM @TestPolaznici t
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.polaznik p
        WHERE p.ime = t.ime AND p.prezime = t.prezime
    );

    -- ID vrednosti se citaju iz baze; ne pretpostavljamo da su 13-19.
    DECLARE @TestId TABLE (oznaka int PRIMARY KEY, polaznikId int UNIQUE);
    INSERT INTO @TestId (oznaka, polaznikId)
    SELECT t.oznaka, p.polaznikId
    FROM @TestPolaznici t
    JOIN dbo.polaznik p ON p.ime = t.ime AND p.prezime = t.prezime;

    -- Vracanje pocetnih vrednosti samo za namenske testne polaznike.
    UPDATE p SET razred = t.razred, skolaId = NULL
    FROM dbo.polaznik p
    JOIN @TestId i ON p.polaznikId = i.polaznikId
    JOIN @TestPolaznici t ON i.oznaka = t.oznaka;

    -- 3. Reset upisa: brisu se SAMO upisi sedam testnih polaznika.
    DELETE po
    FROM dbo.pohadja po
    JOIN @TestId i ON po.polaznikId = i.polaznikId;

    DECLARE @TestUpisi TABLE (
        oznaka int NOT NULL,
        kursId int NOT NULL,
        ocena int NULL,
        PRIMARY KEY (oznaka, kursId)
    );

    INSERT INTO @TestUpisi (oznaka, kursId, ocena)
    VALUES
        (1, 1, 1),    -- Ana: kurs 1 -> kurs 2, ocena NULL
        (2, 2, 1),    -- Marko: kurs 2 -> kurs 3, ocena NULL
        (3, 4, 1),    -- Nikola: samo ispis sa najnizeg kursa
        (4, 1, 1),    -- Jelena: vec pohadja ciljni kurs 2
        (4, 2, 4),    -- Postojeca ocena mora ostati 4
        (5, 3, NULL), -- Milica: neocenjeni upis za brisanje
        (5, 1, 5),    -- Ovaj ocenjeni upis se ne brise
        (7, 2, 3),    -- Stefan: primer za izmenu ocene
        (7, 4, NULL); -- Stefan: jos jedan neocenjeni upis
    -- Luka (oznaka 6) nema nijedan upis, za testiranje novog upisa.

    INSERT INTO dbo.pohadja (polaznikId, kursId, ocena)
    SELECT i.polaznikId, u.kursId, u.ocena
    FROM @TestUpisi u
    JOIN @TestId i ON u.oznaka = i.oznaka;

    COMMIT TRANSACTION;

    -- 4. Provera rezultata samo za testne podatke.
    SELECT p.polaznikId, p.ime, p.prezime, p.razred,
           po.kursId, k.naziv AS kurs, po.ocena,
           CASE WHEN po.kursId IS NULL THEN N'Nije upisan'
                WHEN po.ocena IS NULL THEN N'Neocenjen'
                ELSE N'Ocenjen' END AS statusUpisa
    FROM @TestId i
    JOIN dbo.polaznik p ON i.polaznikId = p.polaznikId
    LEFT JOIN dbo.pohadja po ON p.polaznikId = po.polaznikId
    LEFT JOIN dbo.kurs k ON po.kursId = k.kursId
    ORDER BY i.oznaka, po.kursId;

    SELECT COUNT(*) AS BrojTestnihUpisa,
           COUNT(CASE WHEN po.ocena = 1 THEN 1 END) AS BrojOcena1,
           COUNT(CASE WHEN po.ocena IS NULL THEN 1 END) AS BrojNeocenjenih
    FROM dbo.pohadja po
    JOIN @TestId i ON po.polaznikId = i.polaznikId;

    PRINT N'Testni podaci su uspesno pripremljeni.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
