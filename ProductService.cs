using System.Data;
using Npgsql;

public class ProductService
{
    private string connectionString = "Host=localhost;Port=5432;Database=ecommercedb;Username=postgres;Password=1234";

    public List<Products> GetAllProducts()
    {
        List<Products> products = new();
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("select * from products", conn);
        var data = cmd.ExecuteReader();
        while (data.Read())
        {
            var product = new Products()
            {
                Id = data.GetInt32(0),
                Name = data.GetString(1),
                Description = data.GetString(2),
                Price = data.GetDecimal(3),
                Category = data.GetString(4),
                StockQuantity = data.GetInt32(5),
                Manufacturer = data.GetString(6)
            };
            products.Add(product);
        }
        return products;
    }

    public Products GetProductById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("select * from products where id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        var data = cmd.ExecuteReader();
        if (data.Read())
        {
            return new Products()
            {
                Id = data.GetInt32(0),
                Name = data.GetString(1),
                Description = data.GetString(2),
                Price = data.GetDecimal(3),
                Category = data.GetString(4),
                StockQuantity = data.GetInt32(5),
                Manufacturer = data.GetString(6)
            };
        }
        return null;
    }

    public void AddProduct(Products product)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var command = new NpgsqlCommand("insert into products(name, description, price, category, stock_quantity, manufacturer) values(@name, @description, @price, @category, @stockQuantity, @manufacturer)", conn);
        command.Parameters.AddWithValue("name", product.Name ?? "");
        command.Parameters.AddWithValue("description", product.Description ?? "");
        command.Parameters.AddWithValue("price", product.Price);
        command.Parameters.AddWithValue("category", product.Category ?? "");
        command.Parameters.AddWithValue("stockQuantity", product.StockQuantity);
        command.Parameters.AddWithValue("manufacturer", product.Manufacturer ?? "");
        var res = command.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("successfully added");
        else System.Console.WriteLine("smth went wrong");
    }

    public void UpdateProduct(Products product)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("update products set name=@name, description=@description, price=@price, category=@category, stock_quantity=@stockQuantity, manufacturer=@manufacturer where id=@id", conn);
        cmd.Parameters.AddWithValue("name", product.Name ?? "");
        cmd.Parameters.AddWithValue("description", product.Description ?? "");
        cmd.Parameters.AddWithValue("price", product.Price);
        cmd.Parameters.AddWithValue("category", product.Category ?? "");
        cmd.Parameters.AddWithValue("stockQuantity", product.StockQuantity);
        cmd.Parameters.AddWithValue("manufacturer", product.Manufacturer ?? "");
        cmd.Parameters.AddWithValue("id", product.Id);
        var res = cmd.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("updated");
        else System.Console.WriteLine("smth went wrong");
    }

    public void DeleteProduct(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("delete from products where id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        var res = cmd.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("deleted");
        else System.Console.WriteLine("smth went wrong");
    }
     public DataSet GetProductsByCategory(string category)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var cmd = new NpgsqlCommand("select * from products where category=@category", conn);
        cmd.Parameters.AddWithValue("category", category);
        var adapter = new NpgsqlDataAdapter(cmd);
        var dataSet = new DataSet();
        adapter.Fill(dataSet);
        return dataSet;
    }
    public DataSet GetUniqueManufacturers()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var cmd = new NpgsqlCommand("select distinct manufacturer from products order by manufacturer", conn);
        var adapter = new NpgsqlDataAdapter(cmd);
        var dataSet = new DataSet();
        adapter.Fill(dataSet);
        return dataSet;
    }
}