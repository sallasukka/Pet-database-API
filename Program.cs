using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

string connectionString = "Data Source=lemmikit.db";

// initialize database
AlustaTietokanta();
// api end points

app.MapGet("/", () => "API toimii!");

// add owner
app.MapPost("/omistajat", (Omistaja omistaja) =>
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();
    komento.CommandText = "INSERT INTO Omistaja (Nimi, Puhelin) VALUES ($n,$p)";
    komento.Parameters.AddWithValue("$n", omistaja.Nimi);
    komento.Parameters.AddWithValue("$p", omistaja.Puhelin);
    komento.ExecuteNonQuery();
    return Results.Created($"/omistajat/{omistaja.Nimi}", omistaja);
});

// add pet
app.MapPost("/lemmikit", (Lemmikki lemmikki) =>
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();
    komento.CommandText = "INSERT INTO Lemmikki (Nimi, Laji, OmistajaId) VALUES($n, $l, $oid)";
    komento.Parameters.AddWithValue("$n", lemmikki.Nimi);
    komento.Parameters.AddWithValue("$l", lemmikki.Laji);
    komento.Parameters.AddWithValue("$oid", lemmikki.OmistajaId);
    komento.ExecuteNonQuery();
    return Results.Created($"/lemmikit/{lemmikki.Nimi}", lemmikki);
});

app.MapGet("/lemmikit", () =>
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();

    var komento = yhteys.CreateCommand();
    komento.CommandText = "SELECT * FROM Lemmikki";

    using var lukija = komento.ExecuteReader();
    var lista = new List<object>();

    while (lukija.Read())
    {
        lista.Add(new
        {
            Id = lukija.GetInt32(0),
            Nimi = lukija.GetString(1),
            Laji = lukija.GetString(2),
            OmistajaId = lukija.GetInt32(3)
        });
    }

    return lista;
});


// find phone number according to pet name
app.MapGet("/etsi-puhelin/{lemmikinNimi}", (string lemmikinNimi) =>
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();
    komento.CommandText = @"
SELECT O.Puhelin FROM Omistaja O
JOIN Lemmikki L ON O.Id = L.OmistajaId
WHERE L.Nimi = $nimi";
    komento.Parameters.AddWithValue("$nimi", lemmikinNimi);
    var tulos = komento.ExecuteScalar();
    return tulos is not null
    ? Results.Ok(new { Puhelin = tulos.ToString() })
    : Results.NotFound("Lemmikkiä ei löytynyt");
});

app.Run();

// methods
void AlustaTietokanta()
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();
    komento.CommandText = @"
CREATE TABLE IF NOT EXISTS Omistaja (Id INTEGER PRIMARY KEY, Nimi TEXT,
Puhelin TEXT);
CREATE TABLE IF NOT EXISTS Lemmikki (Id INTEGER PRIMARY KEY, Nimi TEXT,
Laji TEXT, OmistajaId INTEGER);";
    komento.ExecuteNonQuery();
}
record Omistaja(string Nimi, string Puhelin);
record Lemmikki(string Nimi, string Laji, int OmistajaId);