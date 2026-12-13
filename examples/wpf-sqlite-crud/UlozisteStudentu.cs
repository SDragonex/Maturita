using Microsoft.Data.Sqlite;

namespace WpfSqliteCrud;

public sealed class UlozisteStudentu(string cesta)
{
    private readonly string _pripojovaciRetezec = new SqliteConnectionStringBuilder
    {
        DataSource = cesta,
        Mode = SqliteOpenMode.ReadWriteCreate,
    }.ToString();

    public void PripravTabulku()
    {
        using var pripojeni = new SqliteConnection(_pripojovaciRetezec);
        pripojeni.Open();
        using var prikaz = pripojeni.CreateCommand();
        prikaz.CommandText = """
            CREATE TABLE IF NOT EXISTS Student (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Jmeno TEXT NOT NULL CHECK (length(trim(Jmeno)) > 0),
                Prijmeni TEXT NOT NULL CHECK (length(trim(Prijmeni)) > 0),
                Vek INTEGER NOT NULL CHECK (Vek >= 0),
                Trida TEXT NOT NULL CHECK (length(trim(Trida)) > 0)
            );
            """;
        prikaz.ExecuteNonQuery();
    }

    public List<Student> NactiVsechny()
    {
        using var pripojeni = new SqliteConnection(_pripojovaciRetezec);
        pripojeni.Open();
        using var prikaz = pripojeni.CreateCommand();
        prikaz.CommandText = """
            SELECT Id, Jmeno, Prijmeni, Vek, Trida
            FROM Student
            ORDER BY Prijmeni, Jmeno, Id;
            """;

        using var data = prikaz.ExecuteReader();
        var studenti = new List<Student>();
        while (data.Read())
        {
            studenti.Add(new Student(
                data.GetInt64(0), data.GetString(1), data.GetString(2),
                data.GetInt32(3), data.GetString(4)));
        }
        return studenti;
    }

    public long Vloz(Student student)
    {
        using var pripojeni = new SqliteConnection(_pripojovaciRetezec);
        pripojeni.Open();
        using var prikaz = pripojeni.CreateCommand();
        prikaz.CommandText = """
            INSERT INTO Student (Jmeno, Prijmeni, Vek, Trida)
            VALUES ($jmeno, $prijmeni, $vek, $trida)
            RETURNING Id;
            """;
        PridejParametry(prikaz, student);
        return (long)prikaz.ExecuteScalar()!;
    }

    public bool Uprav(Student student)
    {
        using var pripojeni = new SqliteConnection(_pripojovaciRetezec);
        pripojeni.Open();
        using var prikaz = pripojeni.CreateCommand();
        prikaz.CommandText = """
            UPDATE Student
            SET Jmeno = $jmeno, Prijmeni = $prijmeni, Vek = $vek, Trida = $trida
            WHERE Id = $id;
            """;
        PridejParametry(prikaz, student);
        prikaz.Parameters.AddWithValue("$id", student.Id);
        return prikaz.ExecuteNonQuery() == 1;
    }

    public bool Smaz(long id)
    {
        using var pripojeni = new SqliteConnection(_pripojovaciRetezec);
        pripojeni.Open();
        using var prikaz = pripojeni.CreateCommand();
        prikaz.CommandText = "DELETE FROM Student WHERE Id = $id;";
        prikaz.Parameters.AddWithValue("$id", id);
        return prikaz.ExecuteNonQuery() == 1;
    }

    private static void PridejParametry(SqliteCommand prikaz, Student student)
    {
        prikaz.Parameters.AddWithValue("$jmeno", student.Jmeno);
        prikaz.Parameters.AddWithValue("$prijmeni", student.Prijmeni);
        prikaz.Parameters.AddWithValue("$vek", student.Vek);
        prikaz.Parameters.AddWithValue("$trida", student.Trida);
    }
}
