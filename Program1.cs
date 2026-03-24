// using System.Data;
// using Microsoft.Data.Sqlite;

// //tietokannan alustus
// string connectionString = "Data Source=lemmikit.db";
// AlustaTietokanta();

// //ui
// while (true)
// {
//     Console.WriteLine("\n1: Lisää omistaja | 2: Lisää lemmikki | 3: Päivitä puh | 4: Etsi puh | 5: Poistu");
//     var valinta = Console.ReadLine();

//     if (valinta == "1") LisaaOmistaja();
//     else if (valinta == "2") LisaaLemmikki();
//     else if (valinta == "3") PaivitaPuhelin();
//     else if (valinta == "4") EtsiPuhelin();
//     else if (valinta == "5") break;

//     //create database
//     void AlustaTietokanta()
//     {
//         using var connection = new SqliteConnection(connectionString);
//         connection.Open();
//         var command = connection.CreateCommand();
//         command.CommandText = @"

//         CREATE TABLE IF NOT EXISTS Omistaja (Id INTEGER PRIMARY KEY, Nimi TEXT, Puhelin TEXT);
//         CREATE TABLE IF NOT EXISTS Lemmikki (Id INTEGER PRIMARY KEY, Nimi TEXT, Laji TEXT, OmistajaId INTEGER, FOREIGN KEY(OmistajaId)
//         REFERENCES Omistaja(Id);";
//         command.ExecuteNonQuery();
//     }

//     //add owner
//     void LisaaOmistaja()
//     {
//         Console.Write("Nimi: "); string nimi = Console.ReadLine();
//         Console.Write("Puhelin: "); string puh = Console.ReadLine();

//         using var connection = new SqliteConnection(connectionString);
//         connection.Open();
//         var command = connection.CreateCommand();
//         command.CommandText = "INSERT INTO Omistaja (Nimi, Puhelin) VALUES ($nimi, $puh)";
//         command.Parameters.AddWithValue("$nimi", nimi);
//         command.Parameters.AddWithValue("$puh", puh);
//         command.ExecuteNonQuery();
//         Console.WriteLine("Omistaja lisätty!");

//     }

//     //add pet
//     void LisaaLemmikki()
//     {
//         Console.Write("Nimi: "); string nimi = Console.ReadLine();
//         Console.Write("Laji: "); string laji = Console.ReadLine();
//         Console.Write("Omistajan ID: "); int omistajaId = int.Parse(Console.ReadLine());

//         using var connection = new SqliteConnection(connectionString);
//         connection.Open();
//         var command = connection.CreateCommand();
//         command.CommandText = "INSERT INTO Lemmikki (Nimi, Laji, OmistajaId) VALUES ($nimi, $laji, $omistajaId)";
//         command.Parameters.AddWithValue("$nimi", nimi);
//         command.Parameters.AddWithValue("$laji", laji);
//         command.Parameters.AddWithValue("$omistajaId", omistajaId);
//         command.ExecuteNonQuery();
//         Console.WriteLine("Lemmikki lisätty!");
//     }

//     //update phone number
//     void PaivitaPuhelin()
//     {
//         Console.Write("Omistajan ID: "); int id = int.Parse(Console.ReadLine());
//         Console.Write("Päivitä puhelinnumero: "); string puh = Console.ReadLine();

//         using var connection = new SqliteConnection(connectionString);
//         connection.Open();
//         var command = connection.CreateCommand();
//         command.CommandText = "UPDATE Omistaja SET Puhelin = $puh WHERE Id = $id";
//         command.Parameters.AddWithValue("$puh", puh);
//         command.Parameters.AddWithValue("$id", id);
//         command.ExecuteNonQuery();
//         Console.WriteLine("Tiedot päivitetty!");
//     }

//     //search phone number
//     void EtsiPuhelin()
//     {
//         Console.Write("Lemmikin nimi: "); string nimi = Console.ReadLine();

//         using var connection = new SqliteConnection(connectionString);
//         connection.Open();
//         var command = connection.CreateCommand();
//         command.CommandText = @"SELECT O.Puhelin FROM Omistaja O
//         JOIN Lemmikki L ON O.Id = L.OmistajaId
//         WHERE L.Nimi = $nimi";
//         command.Parameters.AddWithValue("$nimi", nimi);

//         var tulos = command.ExecuteScalar();
//         Console.WriteLine(tulos != null ? $"Omistajan numero: {tulos}" : "Lemmikkiä ei löytynyt.");
//     }
// }