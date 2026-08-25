using System.Data;
var productService = new ProductService();
void Products()
{
    while (true)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine(@"1-Show all products
2-Find product by Id
3-Add product
4-Update product
5-Delete product
0-Back");
        var action = Console.ReadLine();
        try
        {
            switch (action)
            {
                case "1":
                    foreach (var pd in productService.GetAllProducts())
                        Console.WriteLine(pd.Id + " " + pd.Name + " " + pd.Price + " " + pd.Category + " " + pd.StockQuantity + " " + pd.Manufacturer);
                    break;

                case "2":
                    Console.Write("Product Id: ");
                    var id = Convert.ToInt32(Console.ReadLine());
                    var product = productService.GetProductById(id);
                    if (product == null) Console.WriteLine("Product not found");
                    else Console.WriteLine(product.Id + " " + product.Name + " " + product.Description + " " + product.Price + " " + product.Category + " " + product.StockQuantity + " " + product.Manufacturer);
                    break;

                case "3":
                    var newProduct = new Products();
                    Console.Write("Name: ");
                    newProduct.Name = Console.ReadLine();
                    Console.Write("Description: ");
                    newProduct.Description = Console.ReadLine();
                    Console.Write("Price: ");
                    newProduct.Price = Convert.ToDecimal(Console.ReadLine());
                    Console.Write("Category: ");
                    newProduct.Category = Console.ReadLine();
                    Console.Write("Stock quantity: ");
                    newProduct.StockQuantity = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Manufacturer: ");
                    newProduct.Manufacturer = Console.ReadLine();
                    productService.AddProduct(newProduct);
                    break;

                case "4":
                    Console.Write("Product Id: ");
                    var idd = Convert.ToInt32(Console.ReadLine());
                    Console.Write("New name: ");
                    var name = Console.ReadLine();
                    Console.Write("New description: ");
                    var description = Console.ReadLine();
                    Console.Write("New price: ");
                    var price = Convert.ToDecimal(Console.ReadLine());
                    Console.Write("New category: ");
                    var category = Console.ReadLine();
                    Console.Write("New stock quantity: ");
                    var stockQuantity = Convert.ToInt32(Console.ReadLine());
                    Console.Write("New manufacturer: ");
                    var manufacturer = Console.ReadLine();
                    productService.UpdateProduct(new Products { Id = idd, Name = name, Description = description, Price = price, Category = category, StockQuantity = stockQuantity, Manufacturer = manufacturer });
                    break;

                case "5":
                    Console.Write("Product Id: ");
                    productService.DeleteProduct(Convert.ToInt32(Console.ReadLine()));
                    break;

                case "0": return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
var customerService = new CustomerService();
void Customers()
{
    while (true)
    {
        Console.WriteLine("===================================================");
        Console.WriteLine(@"1-Show all customers
2-Find customer by Id
3-Add customer
4-Update customer
5-Delete customer
0-Back");
        var action = Console.ReadLine();
        try
        {
            switch (action)
            {
                case "1":
                    foreach (var c in customerService.GetAllCustomers())
                        Console.WriteLine(c.Id + " " + c.FirstName + " " + c.LastName + " " + c.Email + " " + c.PhoneNumber + " " + c.RegistrationDate.ToShortDateString());
                    break;
                case "2":
                    Console.Write("Customer Id: ");
                    var searchId = Convert.ToInt32(Console.ReadLine());
                    var customer = customerService.GetCustomerId(searchId);
                    if (customer == null) Console.WriteLine("Customer not found");
                    else Console.WriteLine(customer.Id + " " + customer.FirstName + " " + customer.LastName + " " + customer.Email + " " + customer.PhoneNumber + " " + customer.Address + " " + customer.RegistrationDate.ToShortDateString());
                    break;

                case "3":
                    var newCustomer = new Customers();
                    Console.Write("First name: ");
                    newCustomer.FirstName = Console.ReadLine();
                    Console.Write("Last name: ");
                    newCustomer.LastName = Console.ReadLine();
                    Console.Write("Email: ");
                    newCustomer.Email = Console.ReadLine();
                    Console.Write("Phone: ");
                    newCustomer.PhoneNumber = Console.ReadLine();
                    Console.Write("Address: ");
                    newCustomer.Address = Console.ReadLine();
                    Console.Write("Registration date (yyyy-MM-dd): ");
                    newCustomer.RegistrationDate = Convert.ToDateTime(Console.ReadLine());
                    customerService.AddCustomer(newCustomer);
                    break;
                case "4":
                    Console.Write("Customer Id: ");
                    var id = Convert.ToInt32(Console.ReadLine());
                    Console.Write("New first name: ");
                    var firstName = Console.ReadLine();
                    Console.Write("New last name: ");
                    var lastName = Console.ReadLine();
                    Console.Write("New email: ");
                    var email = Console.ReadLine();
                    Console.Write("New phone: ");
                    var phone = Console.ReadLine();
                    Console.Write("New address: ");
                    var address = Console.ReadLine();
                    customerService.UpdateCustomer(new Customers { Id = id, FirstName = firstName, LastName = lastName, Email = email, PhoneNumber = phone, Address = address });
                    break;
                case "5":
                    Console.Write("Customer Id: ");
                    customerService.DeleteCustomer(Convert.ToInt32(Console.ReadLine()));
                    break;

                case "0": return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
var orderService = new OrderService();


void Orders()
{
    while (true)
    {
        Console.WriteLine("==================================================");
        Console.WriteLine(@"1-Show all orders
2-Add order
3-Update order
4-Delete order
0-Back");
    var action = Console.ReadLine();
    try
        {
        switch (action)
            {
                case "1":
                    foreach (var ord in orderService.GetAllOrders())
                        Console.WriteLine(ord.Id + " " + ord.CustomerId + " " + ord.ProductId + " " + ord.OrderDate + " " + ord.Quantity + " " + ord.TotalPrice + " " + ord.Status);
                    break;

                case "2":
                    var newOrder = new Orders();
                    Console.Write("Customer Id: ");
                    newOrder.CustomerId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Product Id: ");
                    newOrder.ProductId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Order date (yyyy-MM-dd HH:mm): ");
                    newOrder.OrderDate = Convert.ToDateTime(Console.ReadLine());
                    Console.Write("Quantity: ");
                    newOrder.Quantity = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Total price: ");
                    newOrder.TotalPrice = Convert.ToDecimal(Console.ReadLine());
                    Console.Write("Status (new/processed/cancelled): ");
                    newOrder.Status = Console.ReadLine();
                    orderService.AddOrder(newOrder);
                    break;

                case "3":
                    Console.Write("Order Id: ");
                    var id = Convert.ToInt32(Console.ReadLine());
                    Console.Write("New quantity: ");
                    var quantity = Convert.ToInt32(Console.ReadLine());
                    Console.Write("New total price: ");
                    var totalPrice = Convert.ToDecimal(Console.ReadLine());
                    Console.Write("New status: ");
                    var status = Console.ReadLine();
                    orderService.UpdateOrder(new Orders { Id = id, Quantity = quantity, TotalPrice = totalPrice, Status = status });
                    break;

                case "4":
                    Console.Write("Order Id: ");
                    orderService.DeleteOrder(Convert.ToInt32(Console.ReadLine()));
                    break;

                case "0": return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}