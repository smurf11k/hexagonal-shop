using HexagonalShop.Domain.Entities;
using HexagonalShop.Domain.Interfaces;
using Microsoft.Data.Sqlite;

namespace HexagonalShop.Infrastructure.Repositories;

public class DatabaseProductRepository : IProductRepository, IDisposable
{
    private readonly SqliteConnection _connection;

    public DatabaseProductRepository(string connectionString = "Data Source=products.db")
    {
        _connection = new SqliteConnection(connectionString);
        _connection.Open();
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        var cmd = _connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Price REAL NOT NULL,
                Photo TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        var products = new List<Product>();
        var cmd = _connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Price, Photo FROM Products";
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            products.Add(Map(reader));
        return products;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        var cmd = _connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Price, Photo FROM Products WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<IEnumerable<Product>> SearchByNameAsync(string name)
    {
        var products = new List<Product>();
        var cmd = _connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Price, Photo FROM Products WHERE Name LIKE $name";
        cmd.Parameters.AddWithValue("$name", $"%{name}%");
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            products.Add(Map(reader));
        return products;
    }

    public async Task AddAsync(Product product)
    {
        var cmd = _connection.CreateCommand();
        cmd.CommandText = "INSERT INTO Products (Name, Price, Photo) VALUES ($name, $price, $photo)";
        cmd.Parameters.AddWithValue("$name", product.Name);
        cmd.Parameters.AddWithValue("$price", product.Price);
        cmd.Parameters.AddWithValue("$photo", product.Photo);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var cmd = _connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Products WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private static Product Map(SqliteDataReader r) =>
        new Product(r.GetInt32(0), r.GetString(1), (decimal)r.GetDouble(2), r.GetString(3));

    public void Dispose() => _connection.Dispose();
}
