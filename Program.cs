using secondProject;





CustomerInformation cs =new CustomerInformation();

while (true)
{
    Console.WriteLine("\n====== CUSTOMER MANAGEMENT ======");
    Console.WriteLine("1. Insert Customer");
    Console.WriteLine("2. View All Customers");
    Console.WriteLine("3. Search Customer");
    Console.WriteLine("4. Update Customer");
    Console.WriteLine("5. Delete Customer");
    

    Console.Write("Enter your choice: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1 : Console.WriteLine("Insert customer details");
            cs.InsertCustomer();
            break;

        case 2:
            Console.WriteLine("view all customers");
            cs.getAllCustomers();
            break;

        case 3:
            Console.WriteLine("search customer");
            cs.searchCustomer();
            break;

        case 4:
            Console.WriteLine("update customer");
            cs.updateCustomer();
            break;

        case 5:
            Console.WriteLine("delete customer details");
            cs.deleteCustomer();
            break;

        case 6:
            Console.WriteLine("Thank you!");
            return;

        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}



