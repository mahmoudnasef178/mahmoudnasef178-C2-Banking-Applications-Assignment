
using System.Globalization;

Console.Write("Application Date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Full Name: ");
string fullName = Console.ReadLine()!;

Console.Write("National ID: ");
string nationalId = Console.ReadLine()!;

Console.Write("Email: ");
string email = Console.ReadLine()!;

Console.Write("Date of Birth (DD/MM/YYYY): ");
DateTime dateOfBirth = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Employment Start Date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Monthly Net Income: ");
decimal monthlyNetIncome = decimal.Parse(Console.ReadLine()!);

Console.Write("Monthly Living Expenses: ");
decimal monthlyLivingExpenses = decimal.Parse(Console.ReadLine()!);

Console.Write("Existing Monthly Debt Payments: ");
decimal existingMonthlyDebtPayments = decimal.Parse(Console.ReadLine()!);

Console.Write("Requested Amount: ");
decimal requestedAmount = decimal.Parse(Console.ReadLine()!);

Console.Write("Duration in Months: ");
int durationInMonths = int.Parse(Console.ReadLine()!);

Console.Write("Annual Interest Rate: ");
decimal annualInterestRate = decimal.Parse(Console.ReadLine()!);


// Format customer information

fullName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(
    fullName.Trim().ToLowerInvariant());

email = email.Trim().ToLowerInvariant();

string emailProvider = email.Substring(email.IndexOf('@') + 1);


// Calculate age

int age = applicationDate.Year - dateOfBirth.Year;

if (applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month &&
    applicationDate.Day < dateOfBirth.Day))
{
    age--;
}


// Calculate employment duration

int employmentDuration = (applicationDate.Year - employmentStartDate.Year) * 12
    + applicationDate.Month - employmentStartDate.Month;

if (applicationDate.Day < employmentStartDate.Day)
{
    employmentDuration--;
}


// Validate customer information

string errorMessage = "";

bool validNationalId = nationalId.Length == 14;

for (int i = 0; i < nationalId.Length; i++)
{
    if (nationalId[i] < '0' || nationalId[i] > '9')
    {
        validNationalId = false;
    }
}

if (!validNationalId)
{
    errorMessage = "Error: National identification number must contain exactly 14 digits.";
}
else if (dateOfBirth > applicationDate)
{
    errorMessage = "Error: Date of birth cannot be in the future.";
}
else if (employmentStartDate > applicationDate)
{
    errorMessage = "Error: Employment start date cannot be in the future.";
}
else if (employmentStartDate < dateOfBirth)
{
    errorMessage = "Error: Employment start date cannot be earlier than the date of birth.";
}
else if (monthlyNetIncome <= 0)
{
    errorMessage = "Error: Monthly net income must be greater than zero.";
}
else if (monthlyLivingExpenses < 0)
{
    errorMessage = "Error: Monthly living expenses cannot be negative.";
}
else if (existingMonthlyDebtPayments < 0)
{
    errorMessage = "Error: Existing monthly debt payments cannot be negative.";
}
else if (requestedAmount <= 0)
{
    errorMessage = "Error: Requested financing amount must be greater than zero.";
}
else if (durationInMonths <= 0)
{
    errorMessage = "Error: Financing duration must be greater than zero.";
}
else if (annualInterestRate < 0)
{
    errorMessage = "Error: Annual interest rate cannot be negative.";
}


// Display result

if (errorMessage != "")
{
    Console.WriteLine(errorMessage);
}
else
{
    string maskedNationalId = new string('*', nationalId.Length - 4)
        + nationalId.Substring(nationalId.Length - 4);

    string customerReference = "LN-"
        + applicationDate.ToString("yyyyMMdd")
        + "-"
        + nationalId.Substring(nationalId.Length - 4);

    Console.WriteLine("\n===== CUSTOMER INFORMATION =====");

    Console.WriteLine("Customer Reference: " + customerReference);
    Console.WriteLine("Application Date: " + applicationDate.ToString("dd/MM/yyyy"));
    Console.WriteLine("Full Name: " + fullName);
    Console.WriteLine("National ID: " + maskedNationalId);
    Console.WriteLine("Email: " + email);
    Console.WriteLine("Email Provider: " + emailProvider);
    Console.WriteLine("Date of Birth: " + dateOfBirth.ToString("dd/MM/yyyy"));
    Console.WriteLine("Age: " + age + " years");
    Console.WriteLine("Employment Start Date: " + employmentStartDate.ToString("dd/MM/yyyy"));
    Console.WriteLine("Employment Duration: " + employmentDuration + " months");
    Console.WriteLine("Monthly Net Income: " + monthlyNetIncome);
    Console.WriteLine("Monthly Living Expenses: " + monthlyLivingExpenses);
    Console.WriteLine("Existing Monthly Debt Payments: " + existingMonthlyDebtPayments);
    Console.WriteLine("Requested Amount: " + requestedAmount);
    Console.WriteLine("Duration: " + durationInMonths + " months");
    Console.WriteLine("Annual Interest Rate: " + annualInterestRate + "%");


    // Financial Assessment

    decimal disposableIncome = monthlyNetIncome
        - monthlyLivingExpenses
        - existingMonthlyDebtPayments;

    decimal currentDTI = existingMonthlyDebtPayments
        / monthlyNetIncome * 100m;


    // Calculate reducing balance monthly installment

    decimal monthlyRate = annualInterestRate / 100m / 12m;

    decimal reducingMonthlyInstallment;

    if (monthlyRate == 0)
    {
        reducingMonthlyInstallment = requestedAmount / durationInMonths;
    }
    else
    {
        decimal rateFactor = (decimal)Math.Pow(
            (double)(1 + monthlyRate), durationInMonths);

        reducingMonthlyInstallment = requestedAmount * monthlyRate * rateFactor
            / (rateFactor - 1);
    }

    reducingMonthlyInstallment = decimal.Round(
        reducingMonthlyInstallment, 2, MidpointRounding.AwayFromZero);


    // Calculate updated financial position

    decimal totalMonthlyDebtAfterFinancing = existingMonthlyDebtPayments
        + reducingMonthlyInstallment;

    decimal updatedDTI = totalMonthlyDebtAfterFinancing
        / monthlyNetIncome * 100m;

    decimal remainingIncome = monthlyNetIncome
        - monthlyLivingExpenses
        - totalMonthlyDebtAfterFinancing;


    // Display Financial Assessment

    Console.WriteLine("\n===== FINANCIAL ASSESSMENT =====");

    Console.WriteLine("Disposable Income: "
        + disposableIncome.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Current DTI: "
        + currentDTI.ToString("N2", CultureInfo.InvariantCulture) + "%");

    Console.WriteLine("Reducing Monthly Installment: "
        + reducingMonthlyInstallment.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Total Monthly Debt After Financing: "
        + totalMonthlyDebtAfterFinancing.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Updated DTI: "
        + updatedDTI.ToString("N2", CultureInfo.InvariantCulture) + "%");

    Console.WriteLine("Remaining Income: "
        + remainingIncome.ToString("N2", CultureInfo.InvariantCulture));
}
