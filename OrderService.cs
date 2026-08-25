using Npgsql;
public class OrderService
{
    private string connectionString = "Host=localhost;Port=5432;Database=InternetShop;Username=postgres;Password=1234";
    public List<Orders> GetAllOrders()
    {
        List<Orders> orders = new();
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("select * from orders", conn);
        var data = cmd.ExecuteReader();
        while (data.Read())
        {
            var order = new Orders()
            {
                Id = data.GetInt32(0),
                CustomerId = data.GetInt32(1),
                ProductId = data.GetInt32(2),
                OrderDate = data.GetDateTime(3),
                Quantity = data.GetInt32(4),
                TotalPrice = data.GetDecimal(5),
                Status = data.GetString(6)
            };
            orders.Add(order);
        }
        return orders;
    }
    public void AddOrder(Orders order)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var command = new NpgsqlCommand("insert into orders(customer_id, product_id, order_date, quantity, total_price, status) values(@customerId, @productId, @orderDate, @quantity, @totalPrice, @status)", conn);
        command.Parameters.AddWithValue("customerId", order.CustomerId);
        command.Parameters.AddWithValue("productId", order.ProductId);
        command.Parameters.AddWithValue("orderDate", order.OrderDate);
        command.Parameters.AddWithValue("quantity", order.Quantity);
        command.Parameters.AddWithValue("totalPrice", order.TotalPrice);
        command.Parameters.AddWithValue("status", order.Status ?? "");
        var res = command.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("successfully added");
        else System.Console.WriteLine("smth went wrong");
    }


    public void UpdateOrder(Orders order)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("update orders set quantity=@quantity, total_price=@totalPrice, status=@status where id=@id", conn);
        cmd.Parameters.AddWithValue("quantity", order.Quantity);
        cmd.Parameters.AddWithValue("totalPrice", order.TotalPrice);
        cmd.Parameters.AddWithValue("status", order.Status ?? "");
        cmd.Parameters.AddWithValue("id", order.Id);
        var res = cmd.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("updated");
        else System.Console.WriteLine("smth went wrong");
    }

    public void DeleteOrder(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("delete from orders where id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        var res = cmd.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("deleted");
        else System.Console.WriteLine("smth went wrong");
    }
    public void GetCustomerWithMaxOrders()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("select c.id, c.first_name, c.last_name, count(o.id) as orders_count from customers c join orders o on o.customer_id = c.id group by c.id, c.first_name, c.last_name order by orders_count desc limit 1", conn);
        var data = cmd.ExecuteReader();
        while (data.Read())
            Console.WriteLine(data["id"] + " " + data["first_name"] + " " + data["last_name"] + " " + data["orders_count"]);
    }
    public void GetOrdersAboveAverageTotalPrice()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("select * from orders where total_price > (select avg(total_price) from orders) order by total_price desc", conn);
        var data = cmd.ExecuteReader();
        while (data.Read())
            Console.WriteLine(data["id"] + " " + data["customer_id"] + " " + data["product_id"] + " " + data["total_price"] + " " + data["status"]);
    }
    public void GetOrdersByCustomer(int customerId)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("select o.id, p.name as product_name, o.order_date, o.quantity, o.total_price, o.status from orders o join products p on o.product_id = p.id where o.customer_id = @customerId order by o.order_date", conn);
        cmd.Parameters.AddWithValue("customerId", customerId);
        var data = cmd.ExecuteReader();
        while (data.Read())
            Console.WriteLine(data["id"] + " | " + data["product_name"] + " " + data["order_date"] + " " + data["quantity"] + " " + data["total_price"] + " " + data["status"]);    }
    
  
}