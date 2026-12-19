int correctPin = 1234;
int attemptsRemaining = 3;
bool isAuthenticated = false;
decimal balance = 15000m;

while (attemptsRemaining > 0 && isAuthenticated == false)
{
    Console.Write("Enter your PIN: ");
    int enteredPin = Convert.ToInt32(Console.ReadLine());

    if (enteredPin == correctPin)
    {
        isAuthenticated = true;
        Console.WriteLine("Login successful!");
    }
    else
    {
        attemptsRemaining--;

        Console.WriteLine("Wrong PIN.");
        Console.WriteLine("Attempts left: " + attemptsRemaining);
    }
}

if (isAuthenticated == false)
{
    Console.WriteLine("Your account is blocked. Access denied.");
}


if (isAuthenticated)
{
    while (true)
    {
        Console.WriteLine("\n===== ATM MENU =====");
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Withdraw Cash");
        Console.WriteLine("3. Deposit Cash");
        Console.WriteLine("4. Exit");

        Console.Write("Choose: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.WriteLine($"Current Balance: {balance:F2} EGP");
                break;

            case "2":
                Console.WriteLine("Withdraw Cash");
                break;

            case "3":
                Console.WriteLine("Deposit Cash");
                break;

            case "4":
                Console.WriteLine("Thank you for using our ATM.");
                break;

            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }

        if (choice == "4")
        {
            break;
        }
    }
}