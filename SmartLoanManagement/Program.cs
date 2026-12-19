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


    // Calculate monthly interest rate

    decimal monthlyRate = annualInterestRate / 100m / 12m;


    // Calculate reducing balance monthly installment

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


    // Calculate flat interest plan

    decimal flatTotalInterest = requestedAmount
        * (annualInterestRate / 100m)
        * durationInMonths / 12m;

    flatTotalInterest = decimal.Round(
        flatTotalInterest, 2, MidpointRounding.AwayFromZero);

    decimal flatMonthlyInstallment = (requestedAmount + flatTotalInterest)
        / durationInMonths;

    flatMonthlyInstallment = decimal.Round(
        flatMonthlyInstallment, 2, MidpointRounding.AwayFromZero);


    // Calculate reducing balance total interest

    decimal reducingTotalInterest = 0;
    decimal outstandingBalance = requestedAmount;

    for (int month = 1; month <= durationInMonths; month++)
    {
        decimal monthlyInterest = decimal.Round(
            outstandingBalance * monthlyRate,
            2,
            MidpointRounding.AwayFromZero);

        reducingTotalInterest += monthlyInterest;

        decimal principalPayment = reducingMonthlyInstallment - monthlyInterest;

        if (month == durationInMonths)
        {
            principalPayment = outstandingBalance;
        }

        outstandingBalance -= principalPayment;
    }

    reducingTotalInterest = decimal.Round(
        reducingTotalInterest, 2, MidpointRounding.AwayFromZero);


    // Calculate total repayment

    decimal flatTotalRepayment = requestedAmount + flatTotalInterest;

    decimal reducingTotalRepayment = requestedAmount + reducingTotalInterest;


    // Calculate differences

    decimal monthlyInstallmentDifference = Math.Abs(
        flatMonthlyInstallment - reducingMonthlyInstallment);

    decimal totalInterestDifference = Math.Abs(
        flatTotalInterest - reducingTotalInterest);

    decimal totalRepaymentDifference = Math.Abs(
        flatTotalRepayment - reducingTotalRepayment);


    // Compare loan plans

    string cheaperPlan;

    if (flatTotalRepayment < reducingTotalRepayment)
    {
        cheaperPlan = "Flat Interest";
    }
    else if (reducingTotalRepayment < flatTotalRepayment)
    {
        cheaperPlan = "Reducing Balance";
    }
    else
    {
        cheaperPlan = "Both plans have the same total cost";
    }


    // Calculate updated financial position

    decimal totalMonthlyDebtAfterFinancing = existingMonthlyDebtPayments
        + reducingMonthlyInstallment;

    decimal updatedDTI = totalMonthlyDebtAfterFinancing
        / monthlyNetIncome * 100m;

    decimal remainingIncome = monthlyNetIncome
        - monthlyLivingExpenses
        - totalMonthlyDebtAfterFinancing;


    // Calculate Risk Level

    string riskLevel;

    if (updatedDTI <= 20m)
    {
        riskLevel = "Low Risk";
    }
    else if (updatedDTI <= 30m)
    {
        riskLevel = "Medium Risk";
    }
    else if (updatedDTI <= 40m)
    {
        riskLevel = "High Risk";
    }
    else
    {
        riskLevel = "Unacceptable Risk";
    }


    // Check Eligibility Policies

    bool isApproved = true;

    string rejectionReasons = "";

    if (age < 21 || age > 60)
    {
        isApproved = false;
        rejectionReasons += "Customer age must be between 21 and 60 years.\n";
    }

    if (monthlyNetIncome < 5000m)
    {
        isApproved = false;
        rejectionReasons += "Monthly net income must be at least 5,000.00 EGP.\n";
    }

    if (employmentDuration < 6)
    {
        isApproved = false;
        rejectionReasons += "Employment duration must be at least 6 completed months.\n";
    }

    if (durationInMonths < 6 || durationInMonths > 60)
    {
        isApproved = false;
        rejectionReasons += "Financing duration must be between 6 and 60 months.\n";
    }

    if (requestedAmount > 500000m)
    {
        isApproved = false;
        rejectionReasons += "Requested financing amount must not exceed 500,000.00 EGP.\n";
    }

    if (updatedDTI > 40m)
    {
        isApproved = false;
        rejectionReasons += "Updated debt-to-income ratio must not exceed 40.00%.\n";
    }

    if (remainingIncome < 2000m)
    {
        isApproved = false;
        rejectionReasons += "Remaining monthly income must be at least 2,000.00 EGP.\n";
    }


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


    // Display Loan Plans Comparison

    Console.WriteLine("\n===== LOAN PLANS COMPARISON =====");

    Console.WriteLine("\nFlat Interest Plan:");

    Console.WriteLine("Monthly Installment: "
        + flatMonthlyInstallment.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Total Interest: "
        + flatTotalInterest.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Total Repayment: "
        + flatTotalRepayment.ToString("N2", CultureInfo.InvariantCulture));


    Console.WriteLine("\nReducing Balance Plan:");

    Console.WriteLine("Monthly Installment: "
        + reducingMonthlyInstallment.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Total Interest: "
        + reducingTotalInterest.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Total Repayment: "
        + reducingTotalRepayment.ToString("N2", CultureInfo.InvariantCulture));


    Console.WriteLine("\nDifferences:");

    Console.WriteLine("Monthly Installment Difference: "
        + monthlyInstallmentDifference.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Total Interest Difference: "
        + totalInterestDifference.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Total Repayment Difference: "
        + totalRepaymentDifference.ToString("N2", CultureInfo.InvariantCulture));

    Console.WriteLine("Cheaper Plan: " + cheaperPlan);


    // Display Risk and Eligibility

    Console.WriteLine("\n===== RISK AND ELIGIBILITY =====");

    Console.WriteLine("Risk Classification: " + riskLevel);

    if (isApproved)
    {
        Console.WriteLine("Application Decision: APPROVED");
    }
    else
    {
        Console.WriteLine("Application Decision: REJECTED");

        Console.WriteLine("\nRejection Reasons:");

        Console.WriteLine(rejectionReasons);
    }


    // Repayment Schedule

    if (isApproved)
    {
        Console.WriteLine("\n===== MONTHLY REPAYMENT SCHEDULE =====");
        Console.WriteLine(
            "No.  Due Date     Opening Balance     Payment     Interest     Principal     Closing Balance");

        decimal scheduleBalance = requestedAmount;

        for (int month = 1; month <= durationInMonths; month++)
        {
            decimal openingBalance = scheduleBalance;

            decimal scheduleInterest = decimal.Round(
                openingBalance * monthlyRate,
                2,
                MidpointRounding.AwayFromZero);

            decimal payment = reducingMonthlyInstallment;

            // Adjust the final payment to clear the remaining balance.
            if (month == durationInMonths ||
                payment >= openingBalance + scheduleInterest)
            {
                payment = openingBalance + scheduleInterest;
            }

            decimal principalPayment = payment - scheduleInterest;

            decimal closingBalance = decimal.Round(
                openingBalance - principalPayment,
                2,
                MidpointRounding.AwayFromZero);

            if (closingBalance < 0m || month == durationInMonths)
            {
                closingBalance = 0m;
            }

            DateTime dueDate = applicationDate.AddMonths(month);

            Console.WriteLine(
                $"{month,-5}" +
                $"{dueDate.ToString("dd/MM/yyyy"),-13}" +
                $"{openingBalance,15:N2}" +
                $"{payment,13:N2}" +
                $"{scheduleInterest,13:N2}" +
                $"{principalPayment,13:N2}" +
                $"{closingBalance,17:N2}");

            scheduleBalance = closingBalance;
        }
    }
}
