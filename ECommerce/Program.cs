using ECommerce_App.Services;

class program
{
    static void Main(String[] args)
    {
        AuthService authService = new AuthService();

        bool isRunning = true;
        bool isAuthenticated = false;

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
                    case 1: Console.Write("Enter the username   :");
                            string userName= Console.ReadLine();

                        Console.Write("enter the password:   ");
                        string password= Console.ReadLine();

                        isAuthenticated=authService.Login(userName, password);

                        if (isAuthenticated)
                        {
                            Console.WriteLine("login successfull");
                            isRunning = false;
                        }
                        else
                        {
                            Console.WriteLine("Invalid username and password");
                        }

                        break;


                    case 2:
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("access data using dapper");
            }
        }
    }
}
