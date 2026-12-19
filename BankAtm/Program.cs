
// Customer authentication settings
int correctPin = 1234;
int attemptsRemaining = 3;
bool isAuthenticated = false;

// Account balance and ATM cash inventory
decimal balance = 15000m;
decimal openingBalance = balance;
int available200Notes = 20;
int available100Notes = 30;

// Track daily and session withdrawals
int dailyWithdrawn = 0;
decimal totalWithdrawn = 0;
decimal totalDeposited = 0;

// Verify customer PIN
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

// Start ATM services after successful authentication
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
                Console.Write("Enter withdrawal amount: ");

                if (!int.TryParse(Console.ReadLine(), out int withdrawalAmount))
                {
                    Console.WriteLine("Invalid amount.");
                    break;
                }

                // Validate withdrawal rules
                if (withdrawalAmount < 100)
                {
                    Console.WriteLine("Minimum withdrawal amount is 100 EGP.");
                    break;
                }

                if (withdrawalAmount > 5000)
                {
                    Console.WriteLine("Maximum withdrawal amount is 5000 EGP.");
                    break;
                }

                if (withdrawalAmount % 100 != 0)
                {
                    Console.WriteLine("Amount must be a multiple of 100.");
                    break;
                }

                if (withdrawalAmount > balance)
                {
                    Console.WriteLine("Insufficient account balance.");
                    break;
                }

                if (dailyWithdrawn + withdrawalAmount > 10000)
                {
                    Console.WriteLine("Daily withdrawal limit exceeded.");
                    break;
                }

                // Calculate banknotes, prioritizing 200 EGP notes
                int notes200 = Math.Min(withdrawalAmount / 200, available200Notes);
                int remainingAmount = withdrawalAmount - (notes200 * 200);
                int notes100 = remainingAmount / 100;

                if (notes100 > available100Notes)
                {
                    Console.WriteLine("ATM does not have enough banknotes for this amount.");
                    break;
                }

                // Update account balance and ATM inventory
                available200Notes -= notes200;
                available100Notes -= notes100;

                balance -= withdrawalAmount;
                dailyWithdrawn += withdrawalAmount;
                totalWithdrawn += withdrawalAmount;

                Console.WriteLine("Withdrawal successful!");
                Console.WriteLine($"200 EGP notes: {notes200}");
                Console.WriteLine($"100 EGP notes: {notes100}");
                Console.WriteLine($"Remaining balance: {balance:F2} EGP");

                break;

            case "3":
                Console.Write("How many banknotes do you want to deposit? ");

                if (!int.TryParse(Console.ReadLine(), out int numberOfNotes) || numberOfNotes <= 0)
                {
                    Console.WriteLine("Invalid number of banknotes.");
                    break;
                }

                int depositAmount = 0;
                int deposited200Notes = 0;
                int deposited100Notes = 0;

                for (int i = 1; i <= numberOfNotes; i++)
                {
                    Console.Write($"Enter banknote {i}: ");

                    if (!int.TryParse(Console.ReadLine(), out int banknote))
                    {
                        Console.WriteLine("Invalid banknote. Rejected.");
                        continue;
                    }

                    if (banknote != 100 && banknote != 200)
                    {
                        Console.WriteLine("Only 100 and 200 EGP banknotes are accepted.");
                        continue;
                    }

                    if (depositAmount + banknote > 20000)
                    {
                        Console.WriteLine("Deposit limit of 20,000 EGP reached.");
                        break;
                    }

                    depositAmount += banknote;

                    if (banknote == 200)
                    {
                        deposited200Notes++;
                    }
                    else
                    {
                        deposited100Notes++;
                    }
                }

                if (depositAmount > 0)
                {
                    balance += depositAmount;
                    totalDeposited += depositAmount;

                    available200Notes += deposited200Notes;
                    available100Notes += deposited100Notes;

                    Console.WriteLine("Deposit successful!");
                    Console.WriteLine($"Accepted deposit: {depositAmount:F2} EGP");
                }
                else
                {
                    Console.WriteLine("No deposit was made.");
                }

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
            Console.WriteLine("\n===== SESSION SUMMARY =====");
            Console.WriteLine($"Opening balance : {openingBalance:F2} EGP");
            Console.WriteLine($"Total withdrawn : {totalWithdrawn:F2} EGP");
            Console.WriteLine($"Total deposited : {totalDeposited:F2} EGP");
            Console.WriteLine($"Final balance   : {balance:F2} EGP");

            if (balance > openingBalance)
            {
                Console.WriteLine("Balance status  : Increased");
            }
            else if (balance < openingBalance)
            {
                Console.WriteLine("Balance status  : Decreased");
            }
            else
            {
                Console.WriteLine("Balance status  : Unchanged");
            }

            break;
        }
    }
}
