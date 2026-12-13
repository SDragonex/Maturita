-- Každá kniha má jednoho autora, jedna kniha může mít více výpůjček.
PRAGMA foreign_keys = ON;
BEGIN;

CREATE TABLE Autori (
    Id INTEGER PRIMARY KEY,
    Jmeno TEXT NOT NULL
);

CREATE TABLE Knihy (
    Id INTEGER PRIMARY KEY,
    Nazev TEXT NOT NULL,
    AutorId INTEGER NOT NULL REFERENCES Autori(Id)
);

CREATE TABLE Vypujcky (
    Id INTEGER PRIMARY KEY,
    KnihaId INTEGER NOT NULL REFERENCES Knihy(Id),
    VypujcenoDne TEXT NOT NULL,
    VracenoDne TEXT,
    CHECK (VracenoDne IS NULL OR VracenoDne >= VypujcenoDne)
);

INSERT INTO Autori (Id, Jmeno) VALUES
    (1, 'Karel Čapek'), (2, 'Karel Hynek Mácha');
INSERT INTO Knihy (Id, Nazev, AutorId) VALUES
    (1, 'Bílá nemoc', 1), (2, 'R.U.R.', 1), (3, 'Máj', 2);
INSERT INTO Vypujcky (KnihaId, VypujcenoDne, VracenoDne) VALUES
    (1, '2026-09-10', '2026-09-20'),
    (1, '2026-10-01', NULL),
    (3, '2026-09-05', '2026-09-12');

COMMIT;

-- Všechny knihy a jejich autoři
SELECT k.Nazev, a.Jmeno AS Autor
FROM Knihy AS k
JOIN Autori AS a ON a.Id = k.AutorId
ORDER BY k.Id;

-- Knihy vybraného autora
SELECT Nazev
FROM Knihy
WHERE AutorId = 1
ORDER BY Id;

-- Aktuálně vypůjčené knihy
SELECT k.Nazev
FROM Knihy AS k
WHERE EXISTS (
    SELECT 1
    FROM Vypujcky AS v
    WHERE v.KnihaId = k.Id AND v.VracenoDne IS NULL
)
ORDER BY k.Id;

-- Počet všech výpůjček včetně knihy bez výpůjčky
SELECT k.Nazev, COUNT(v.Id) AS PocetVypujcek
FROM Knihy AS k
LEFT JOIN Vypujcky AS v ON v.KnihaId = k.Id
GROUP BY k.Id, k.Nazev
ORDER BY k.Id;
