using System.Data;
using Npgsql;
public class CustomerService
{
    private string connectionString = "Host=localhost;Port=5432;Database=InternetShop;Username=postgres;Password=1234";
    public List<Customers> GetAllCustomers()
    {
        List<Customers> customers = new();
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("select * from Customers", conn);
        var data = cmd.ExecuteReader();
        while (data.Read())
        {
            var customer = new Customers()
            {
                Id = data.GetInt32(0),
                FirstName = data.GetString(1),
                LastName = data.GetString(2),
                Email = data.GetString(3),
                PhoneNumber = data.GetString(4),
                Address = data.GetString(5),
                RegistrationDate = data.GetDateTime(6)
            };
            customers.Add(customer);
        }
        return customers;
    }
    public Customers GetCustomerId(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand($"select * from Customers where Id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        var data = cmd.ExecuteReader();
        if (data.Read())
        {
            var customer = new Customers()
            {
                Id = data.GetInt32(0),
                FirstName = data.GetString(1),
                LastName = data.GetString(2),
                Email = data.GetString(3),
                PhoneNumber = data.GetString(4),
                Address = data.GetString(5),
                RegistrationDate = data.GetDateTime(6)
            };
            return customer;
        }
        return null;
    }
    public void AddCustomer(Customers customer)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand($"insert into Customers (firstname, lastname, email, phonenumber, address, registrationdate) values (@firstname, @lastname, @email, @phonenumber, @address, @registrationdate)", conn);
        cmd.Parameters.AddWithValue("firstname", customer.FirstName ?? "");
        cmd.Parameters.AddWithValue("lastname", customer.LastName ?? "");
        cmd.Parameters.AddWithValue("email", customer.Email ?? "");
        cmd.Parameters.AddWithValue("phonenumber", customer.PhoneNumber ?? "");
        cmd.Parameters.AddWithValue("address", customer.Address ?? "");
        cmd.Parameters.AddWithValue("registrationdate", customer.RegistrationDate);
        var res = cmd.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("successfully added");
        else System.Console.WriteLine("smth went wrong");
    }
    public void UpdateCustomer(Customers customer)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand($"update Customers set firstname = @firstname, lastname = @lastname, email = @email, phonenumber = @phonenumber, address = @address, registrationdate = @registrationdate where id = @id", conn);
        cmd.Parameters.AddWithValue("id", customer.Id);
        cmd.Parameters.AddWithValue("firstname", customer.FirstName ?? "");
        cmd.Parameters.AddWithValue("lastname", customer.LastName ?? "");
        cmd.Parameters.AddWithValue("email", customer.Email ?? "");
        cmd.Parameters.AddWithValue("phonenumber", customer.PhoneNumber ?? "");
        cmd.Parameters.AddWithValue("address", customer.Address ?? "");
        cmd.Parameters.AddWithValue("registrationdate", customer.RegistrationDate);
        var res = cmd.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("successfully updated");
        else System.Console.WriteLine("smth went wrong");
    }
    public void DeleteCustomer(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand($"delete from Customers where id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        var res = cmd.ExecuteNonQuery();
        if (res > 0) System.Console.WriteLine("successfully deleted");
        else System.Console.WriteLine("smth went wrong");
    }
    public DataSet GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var cmd = new NpgsqlCommand("select * from customers where registration_date between @startDate and @endDate order by registration_date", conn);
        cmd.Parameters.AddWithValue("startDate", startDate);
        cmd.Parameters.AddWithValue("endDate", endDate);
        var adapter = new NpgsqlDataAdapter(cmd);
        var dataSet = new DataSet();
        adapter.Fill(dataSet);
        return dataSet;
    }
}
