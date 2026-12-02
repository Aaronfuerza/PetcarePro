using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace PetCarePro
{
    // Deze klasse regelt alles met de database
    internal static class Db
    {
        // Pad naar de database file
        private static string dbPad = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "petcarepro.db");
        private static string verbinding = "Data Source=" + dbPad + ";Version=3;";

        // Maak de database en tabellen aan als ze nog niet bestaan
        public static void MaakDatabaseAan()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dbPad));

            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();

            // tabellen
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Animals (
    AnimalId INTEGER PRIMARY KEY AUTOINCREMENT,
    Naam TEXT NOT NULL,
    Soort TEXT NOT NULL,
    Ras TEXT,
    Leeftijd INTEGER,
    Opmerking TEXT
);";
            cmd.ExecuteNonQuery();

            // user login
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Users (
    UserId INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    Role TEXT NOT NULL
);";
            cmd.ExecuteNonQuery();

            // medische notities
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS MedicalNotes (
    NoteId INTEGER PRIMARY KEY AUTOINCREMENT,
    AnimalId INTEGER NOT NULL,
    Datum TEXT NOT NULL,
    Type TEXT,
    Notitie TEXT NOT NULL,
    Medicatie TEXT,
    Vet TEXT,
    FollowUp TEXT
);";
            cmd.ExecuteNonQuery();

            // owner tabellen
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Owners (
    OwnerId INTEGER PRIMARY KEY AUTOINCREMENT,
    Naam TEXT NOT NULL,
    Telefoon TEXT,
    Email TEXT,
    Adres TEXT
);";
            cmd.ExecuteNonQuery();

            // kopellen
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS AnimalOwners (
    AnimalId INTEGER NOT NULL,
    OwnerId INTEGER NOT NULL,
    PRIMARY KEY (AnimalId)
);";
            cmd.ExecuteNonQuery();

            // verblijf
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Verblijven (
    VerblijfId INTEGER PRIMARY KEY AUTOINCREMENT,
    AnimalId INTEGER NOT NULL,
    Inchecken TEXT NOT NULL,
    Uitchecken TEXT NOT NULL,
    Notitie TEXT
);";
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        
        public static void MaakAdminAan()
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Users;";
            long aantalGebruikers = (long)cmd.ExecuteScalar();

            if (aantalGebruikers == 0)
            {
               
                cmd.CommandText = "INSERT INTO Users (Username, Password, Role) VALUES ('admin', 'admin123', 'Admin');";
                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }

        //  check voor de inlog
        public static bool Inloggen(string gebruikersnaam, string wachtwoord, out string rol)
        {
            rol = "";

            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Role FROM Users WHERE Username=@u AND Password=@p;";
            cmd.Parameters.AddWithValue("@u", gebruikersnaam);
            cmd.Parameters.AddWithValue("@p", wachtwoord);

            object resultaat = cmd.ExecuteScalar();
            conn.Close();

            if (resultaat == null)
            {
                return false; // als het niet werkt !
            }

            rol = resultaat.ToString();
            return true;
        }

       
        public static DataTable GetDieren()
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Animals;";

            SQLiteDataReader reader = cmd.ExecuteReader();
            DataTable tabel = new DataTable();
            tabel.Load(reader);

            conn.Close();
            return tabel;
        }

       
        public static DataTable GetDierenMetEigenaar()
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT a.AnimalId, a.Naam, a.Soort, a.Ras, a.Leeftijd, a.Opmerking,
       o.OwnerId, o.Naam AS EigenaarNaam, o.Telefoon, o.Email
FROM Animals a
LEFT JOIN AnimalOwners ao ON ao.AnimalId = a.AnimalId
LEFT JOIN Owners o ON o.OwnerId = ao.OwnerId
ORDER BY a.AnimalId DESC;";

            DataTable tabel = new DataTable();
            SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
            adapter.Fill(tabel);

            conn.Close();
            return tabel;
        }

       
        public static void VoegDierToe(string naam, string soort, string ras, int leeftijd, string opmerking)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Animals (Naam, Soort, Ras, Leeftijd, Opmerking) VALUES (@naam, @soort, @ras, @leeftijd, @opmerking);";
            cmd.Parameters.AddWithValue("@naam", naam);
            cmd.Parameters.AddWithValue("@soort", soort);
            cmd.Parameters.AddWithValue("@ras", ras);
            cmd.Parameters.AddWithValue("@leeftijd", leeftijd);
            cmd.Parameters.AddWithValue("@opmerking", opmerking);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        
        public static void WijzigDier(int animalId, string naam, string soort, string ras, int leeftijd, string opmerking)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Animals
SET Naam = @naam, Soort = @soort, Ras = @ras, Leeftijd = @leeftijd, Opmerking = @opmerking
WHERE AnimalId = @id;";
            cmd.Parameters.AddWithValue("@naam", naam);
            cmd.Parameters.AddWithValue("@soort", soort);
            cmd.Parameters.AddWithValue("@ras", ras);
            cmd.Parameters.AddWithValue("@leeftijd", leeftijd);
            cmd.Parameters.AddWithValue("@opmerking", opmerking);
            cmd.Parameters.AddWithValue("@id", animalId);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        
        public static void VerwijderDier(int animalId)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Animals WHERE AnimalId = @id;";
            cmd.Parameters.AddWithValue("@id", animalId);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public static DataTable GetEigenaren()
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Owners ORDER BY Naam;";

            SQLiteDataReader reader = cmd.ExecuteReader();
            DataTable tabel = new DataTable();
            tabel.Load(reader);

            conn.Close();
            return tabel;
        }

        
        public static void VoegEigenaarToe(string naam, string telefoon, string email, string adres)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Owners (Naam, Telefoon, Email, Adres) VALUES (@naam, @tel, @email, @adres);";
            cmd.Parameters.AddWithValue("@naam", naam);
            cmd.Parameters.AddWithValue("@tel", telefoon);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@adres", adres);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

      
        // verwijdert ook de koppelingen; de dieren zelf blijven bestaan
        public static void VerwijderEigenaar(int ownerId)
        {
            using (SQLiteConnection conn = new SQLiteConnection(verbinding))
            {
                conn.Open();
                using (SQLiteTransaction transactie = conn.BeginTransaction())
                {
                    SQLiteCommand cmd = conn.CreateCommand();
                    cmd.CommandText = "DELETE FROM AnimalOwners WHERE OwnerId = @id; DELETE FROM Owners WHERE OwnerId = @id;";
                    cmd.Parameters.AddWithValue("@id", ownerId);
                    cmd.ExecuteNonQuery();
                    transactie.Commit();
                }
            }
        }

        public static void KoppelEigenaarAanDier(int animalId, int ownerId)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            
            cmd.CommandText = @"
INSERT INTO AnimalOwners (AnimalId, OwnerId)
VALUES (@aid, @oid)
ON CONFLICT(AnimalId) DO UPDATE SET OwnerId = excluded.OwnerId;";
            cmd.Parameters.AddWithValue("@aid", animalId);
            cmd.Parameters.AddWithValue("@oid", ownerId);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public static DataTable GetMedischeNotities(int animalId)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM MedicalNotes WHERE AnimalId = @id ORDER BY NoteId DESC;";
            cmd.Parameters.AddWithValue("@id", animalId);

            SQLiteDataReader reader = cmd.ExecuteReader();
            DataTable tabel = new DataTable();
            tabel.Load(reader);

            conn.Close();
            return tabel;
        }

       
        public static void VoegMedischeNotitieToe(int animalId, DateTime datum, string type, string notitie, string medicatie, string dierenarts, string followUp)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO MedicalNotes (AnimalId, Datum, Type, Notitie, Medicatie, Vet, FollowUp)
VALUES (@aid, @datum, @type, @notitie, @medicatie, @vet, @followup);";
            cmd.Parameters.AddWithValue("@aid", animalId);
            cmd.Parameters.AddWithValue("@datum", datum.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@notitie", notitie);
            cmd.Parameters.AddWithValue("@medicatie", medicatie);
            cmd.Parameters.AddWithValue("@vet", dierenarts);
            cmd.Parameters.AddWithValue("@followup", followUp);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

      
        public static DataTable GetVerblijven()
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT v.VerblijfId, a.Naam AS Dier, a.Soort, v.Inchecken, v.Uitchecken, v.Notitie, v.AnimalId
FROM Verblijven v
JOIN Animals a ON a.AnimalId = v.AnimalId
ORDER BY v.Inchecken DESC;";

            DataTable tabel = new DataTable();
            SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
            adapter.Fill(tabel);

            conn.Close();
            return tabel;
        }

       
        public static DataTable GetVerblijvenOpDatum(DateTime datum)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT a.Naam AS Dier, a.Soort, v.Inchecken, v.Uitchecken, v.Notitie
FROM Verblijven v
JOIN Animals a ON a.AnimalId = v.AnimalId
WHERE @datum BETWEEN v.Inchecken AND v.Uitchecken
ORDER BY a.Naam;";
            cmd.Parameters.AddWithValue("@datum", datum.ToString("yyyy-MM-dd"));

            DataTable tabel = new DataTable();
            SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
            adapter.Fill(tabel);

            conn.Close();
            return tabel;
        }

        
        public static void VoegVerblijfToe(int animalId, DateTime inchecken, DateTime uitchecken, string notitie)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Verblijven (AnimalId, Inchecken, Uitchecken, Notitie) VALUES (@aid, @in, @uit, @notitie);";
            cmd.Parameters.AddWithValue("@aid", animalId);
            cmd.Parameters.AddWithValue("@in", inchecken.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@uit", uitchecken.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@notitie", notitie);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

      
        public static void VerwijderVerblijf(int verblijfId)
        {
            SQLiteConnection conn = new SQLiteConnection(verbinding);
            conn.Open();

            SQLiteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Verblijven WHERE VerblijfId = @id;";
            cmd.Parameters.AddWithValue("@id", verblijfId);
            cmd.ExecuteNonQuery();

            conn.Close();
        }
































     
        public static void EnsureCreated() => MaakDatabaseAan();
        public static void EnsureAdminUser() => MaakAdminAan();
        public static bool TryLogin(string u, string p, out string role) => Inloggen(u, p, out role);
        public static DataTable GetAnimals() => GetDieren();
        public static DataTable GetAnimalsWithOwner() => GetDierenMetEigenaar();
        public static void AddAnimal(string naam, string soort, string ras, int leeftijd, string opmerking) => VoegDierToe(naam, soort, ras, leeftijd, opmerking);
        public static void UpdateAnimal(int id, string naam, string soort, string ras, int leeftijd, string opmerking) => WijzigDier(id, naam, soort, ras, leeftijd, opmerking);
        public static void DeleteAnimal(int id) => VerwijderDier(id);
        public static DataTable GetOwners() => GetEigenaren();
        public static void AddOwner(string naam, string tel, string email, string adres) => VoegEigenaarToe(naam, tel, email, adres);
        public static void DeleteOwner(int id) => VerwijderEigenaar(id);
        public static void LinkOwnerToAnimal(int aid, int oid) => KoppelEigenaarAanDier(aid, oid);
        public static DataTable GetMedicalNotes(int id) => GetMedischeNotities(id);
        public static void AddMedicalNote(int aid, DateTime datum, string type, string notitie, string medicatie, string vet, string followUp) => VoegMedischeNotitieToe(aid, datum, type, notitie, medicatie, vet, followUp);
        public static void AddVerblijf(int aid, DateTime inc, DateTime uit, string notitie) => VoegVerblijfToe(aid, inc, uit, notitie);
        public static void DeleteVerblijf(int id) => VerwijderVerblijf(id);
    }
}
