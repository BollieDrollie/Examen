namespace OefLes1;

using Microsoft.Data.Sqlite;

class Webshop
{
    static void Main()
    {
        try
        {
            using var connection = new SqliteConnection("Data Source=webshop.db");
            connection.Open();
            Console.WriteLine("Verbinding met webshop.db geopend.");

            using var createCommand = connection.CreateCommand();
            createCommand.CommandText = @"
                CREATE TABLE IF NOT EXISTS products (
                    id INTEGER PRIMARY KEY,
                    name TEXT NOT NULL,
                    category TEXT NOT NULL,
                    price REAL
                );";
            createCommand.ExecuteNonQuery();
            Console.WriteLine("Tabel 'products' aangemaakt.");

            using var insertCommand = connection.CreateCommand();
            insertCommand.CommandText = @"
                INSERT INTO products (name, category, price)
                VALUES ($name, $category, $price);";
            insertCommand.Parameters.AddWithValue("$name", "Gaming Mouse");
            insertCommand.Parameters.AddWithValue("$category", "Elektronica");
            insertCommand.Parameters.AddWithValue("$price", 49.99);
            insertCommand.ExecuteNonQuery();
            Console.WriteLine("Product 'Gaming Mouse' toegevoegd.");

            using var updateCommand = connection.CreateCommand();
            updateCommand.CommandText =
                "UPDATE products SET price = $price WHERE id = $id;";
            updateCommand.Parameters.AddWithValue("$price", 39.99);
            updateCommand.Parameters.AddWithValue("$id", 1);
            updateCommand.ExecuteNonQuery();
            Console.WriteLine("Prijs van product met ID 1 aangepast naar 39.99.");
        }
        catch (SqliteException ex)
        {
            Console.WriteLine("Databasefout: " + ex.Message);
        }
    }
}
