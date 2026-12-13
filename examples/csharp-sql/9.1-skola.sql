-- Spusť v prázdné databázi SQLite.
BEGIN;

CREATE TABLE Student (
    Id INTEGER PRIMARY KEY,
    Jmeno TEXT NOT NULL,
    Prijmeni TEXT NOT NULL,
    Vek INTEGER NOT NULL CHECK (Vek >= 0),
    Trida TEXT NOT NULL
);

-- Vložení několika studentů
INSERT INTO Student (Jmeno, Prijmeni, Vek, Trida) VALUES
    ('Jan', 'Novák', 18, 'IT4A'),
    ('Ema', 'Dobrá', 18, 'IT4A'),
    ('Iva', 'Malá', 18, 'IT4B'),
    ('Adam', 'Bílý', 19, 'IT4B');

-- Změna věku jediného studenta
UPDATE Student SET Vek = 19 WHERE Id = 2;

-- Odstranění jediného studenta
DELETE FROM Student WHERE Id = 3;

COMMIT;

-- Všichni studenti
SELECT Id, Jmeno, Prijmeni, Vek, Trida
FROM Student
ORDER BY Id;

-- Studenti z IT4A
SELECT Id, Jmeno, Prijmeni, Vek, Trida
FROM Student
WHERE Trida = 'IT4A'
ORDER BY Id;

-- Všichni studenti seřazení podle příjmení
SELECT Jmeno, Prijmeni, Trida
FROM Student
ORDER BY Prijmeni, Jmeno, Id;
