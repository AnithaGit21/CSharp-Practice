using ECommerce_App.models;
using ECommerce_App.Services;

class program
{
    static void Main(String[] args)
    {
        AuthService authService = new AuthService();

        bool isRunning = true;
        bool isAuthenticated = false;
        User? loggedInUser = null;

        while (isRunning)
        {

            if (!isAuthenticated)
            {
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Exit");

                Console.Write("Enter your choice:   ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter the username   :");
                        string userName = Console.ReadLine();

                        Console.Write("enter the password:   ");
                        string password = Console.ReadLine();




                         loggedInUser = authService.Login(userName, password);

                        if (loggedInUser != null)
                        {
                            Console.WriteLine("Login successful!");

                            Console.WriteLine("Username: " + loggedInUser.Username);
                            Console.WriteLine("Role ID: " + loggedInUser.RoleId);

                            isAuthenticated = true;
                        }
                        else
                        {
                            Console.WriteLine("Invalid username or password!");
                        }

                        break;

                    case 2:
                        isRunning = false;
                        Console.WriteLine("Thank you!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            else
            {
                



                switch (loggedInUser!.RoleId)
                {
                    case 1:
                        
                        Console.WriteLine(" Admin Dashboard!");
                        Console.WriteLine("1. Add Product");
                        Console.WriteLine("2. Update Product");
                        Console.WriteLine("3. Delete Product");
                        Console.WriteLine("4. View Products");
                        Console.WriteLine("5. Logout");

                        Console.Write("Enter your choice: ");
                        int Choice1 = Convert.ToInt32(Console.ReadLine());


                        switch (Choice1)
                        {
                            case 1:
                                Console.WriteLine("Add Product");
                                break;

                            case 2:
                                Console.WriteLine("Update Product");
                                break;

                            case 3:
                                Console.WriteLine("Delete Product");
                                break;

                            case 4:
                                Console.WriteLine("View Products");
                                break;

                            case 5:
                                isAuthenticated = false;
                                loggedInUser = null;
                                Console.WriteLine("Admin logged out successfully!");
                                break;

                            default:
                                Console.WriteLine("Invalid choice!");
                                break;
                        }
                        
                        break;
                
                    case 2:
                        Console.WriteLine(" Customer Dashboard!");
                        Console.WriteLine("1. View Products");
                        Console.WriteLine("2. Place Order");
                        Console.WriteLine("3. View My Orders");
                        Console.WriteLine("4. Logout");

                        Console.Write("Enter your choice: ");
                        int Choice2 = Convert.ToInt32(Console.ReadLine());


                        switch (Choice2)
                        {
                            
                            case 1:
                                Console.WriteLine("View Products");
                                break;

                            case 2:
                                Console.WriteLine("Place Order");
                                break;

                            case 3:
                                Console.WriteLine("View My Orders");
                                break;

                            case 4:
                                isAuthenticated = false;
                                loggedInUser = null;
                                Console.WriteLine("Customer logged out successfully!");
                                break;

                            default:
                                Console.WriteLine("Invalid choice!");
                                break;
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid user role!");
                        isAuthenticated = false;
                        break;
                }

               
            }
        }
    }
}
