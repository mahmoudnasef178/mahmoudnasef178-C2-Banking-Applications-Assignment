int correctPin = 1234;
int attemptsRemaining = 3;
bool isAuthenticated = false;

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