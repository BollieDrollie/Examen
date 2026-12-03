namespace OefLes1;

using System;
using Microsoft.Data.Sqlite;

class Bib
{
    static void Main()
    {
        try
        {
            using var connection = new SqliteConnection("Data Source=library.db");
            connection.Open();
            Console.WriteLine("Verbinding met library.db geopend.");

            var createCmd = connection.CreateCommand();
            createCmd.CommandText = @"
               CREATE TABLE IF NOT EXISTS books (
                id INTEGER PRIMARY KEY,
                title TEXT NOT NULL,
                author TEXT NOT NULL,
                price REAL
               );";
            
            createCmd.ExecuteNonQuery();
            Console.WriteLine("Tabel 'books' aangemaakt.");

            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText =
                "INSERT INTO books (title, author, price) VALUES ($title, $author, $price);";
            insertCmd.Parameters.AddWithValue("$title", "Harry Potter");
            insertCmd.Parameters.AddWithValue("$author", "J.K. Rowling");
            insertCmd.Parameters.AddWithValue("$price", 19.99);
            insertCmd.ExecuteNonQuery();
            Console.WriteLine("Boek 'Harry Potter' toegevoegd.");

            var updateCmd = connection.CreateCommand();
            updateCmd.CommandText = "UPDATE books SET price = $price WHERE id = $id;";
            updateCmd.Parameters.AddWithValue("$price", 24.99);
            updateCmd.Parameters.AddWithValue("$id", 1);
            updateCmd.ExecuteNonQuery();
            Console.WriteLine("Prijs van boek met ID 1 aangepast naar 24.99.");
        }
        catch (SqliteException ex)
        {
            Console.WriteLine("Databasefout: " + ex.Message);
        }
    }
}
