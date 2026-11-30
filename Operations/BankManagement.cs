using System.Globalization;
using System.Net.Mail;
using EntityFramework_Session04.Data;
using EntityFramework_Session04.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework_Session04.Operations;

internal class BankManagement
{
    public static void Run()
    {
        using var db = new AppDbContext();

        try
        {
            DbInitializer.DataSeed(db);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Could not connect to or prepare the database.");
            Console.WriteLine(ex.GetBaseException().Message);
            return;
        }

        while (true)
        {
            Console.Clear();
            PrintMenu();
            int choice = ReadChoice("Enter choice: ", 0, 5);
            if (choice == 0)
            {
                Console.WriteLine("Connection closed.");
                break;
            }

            try
            {
                switch (choice)
                {
                    case 1: AddCustomer(db); break;
                    case 2: OpenAccount(db); break;
                    case 3: UpdateAccountStatus(db); break;
                    case 4: RemoveAccountFromCustomer(db); break;
                    case 5: ListCustomersWithAccounts(db); break;
                }
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("The operation could not be saved: " + ex.GetBaseException().Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("The operation failed: " + ex.GetBaseException().Message);
            }

            PauseForMenu();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("============================================");
        Console.WriteLine("       National Bank - Management");
        Console.WriteLine("============================================");
        Console.WriteLine("1) Add a new Customer");
        Console.WriteLine("2) Open a new Account for a Customer");
        Console.WriteLine("3) Update Account Status (Active / Closed)");
        Console.WriteLine("4) Remove an Account from a Customer");
        Console.WriteLine("5) List all Customers (with accounts)");
        Console.WriteLine("0) Exit");
        Console.WriteLine("--------------------------------------------");
    }

    private static void AddCustomer(AppDbContext db)
    {
        Console.WriteLine("--- Add New Customer ---");
        string fullName = ReadRequired("Full Name: ");
        string nationalId = ReadRequired("National ID: ");
        DateTime dateOfBirth = ReadDate("Date of Birth (yyyy-MM-dd): ");
        string email = ReadEmail("Email: ");
        string phone = ReadRequired("Phone: ");
        string address = ReadRequired("Address: ");
        CustomerType customerType = ReadCustomerType();

        if (db.Customers.Any(x => x.NationalId == nationalId))
        {
            Console.WriteLine("A customer with this National ID already exists.");
            return;
        }

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dateOfBirth,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = customerType
        };

        db.Customers.Add(customer);
        db.SaveChanges();
        Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
    }

    private static void OpenAccount(AppDbContext db)
    {
        Console.WriteLine("--- Open New Account ---");
        string accountNumber = ReadRequired("Account Number: ");
        AccountType accountType = ReadAccountType();
        string branchCode = ReadRequired("Branch Code: ").ToUpperInvariant();
        int customerId = ReadChoice("Customer Id: ", 1, int.MaxValue);
        OwnershipType ownershipType = ReadOwnershipType();

        if (db.Accounts.Any(x => x.AccountNumber == accountNumber))
        {
            Console.WriteLine("An account with this number already exists.");
            return;
        }

        var branch = db.Branches.Find(branchCode);
        if (branch is null)
        {
            Console.WriteLine($"Branch '{branchCode}' was not found. Account was not created.");
            return;
        }

        if (!db.Customers.Any(x => x.Id == customerId))
        {
            Console.WriteLine($"Customer {customerId} was not found. Account was not created.");
            return;
        }

        var account = new Account
        {
            AccountNumber = accountNumber,
            AccountType = accountType,
            CurrentBalance = 0m,
            OpeningDate = DateTime.Today,
            BranchCode = branch.Code
        };
        var ownership = new CustomerAccount
        {
            CustomerId = customerId,
            AccountNumber = accountNumber,
            OwnershipType = ownershipType,
            OwnershipStartDate = DateTime.Today,
            AccountStatus = AccountStatus.Active
        };

        db.Accounts.Add(account);
        db.CustomerAccounts.Add(ownership);
        db.SaveChanges();
        Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner.");
    }

    private static void UpdateAccountStatus(AppDbContext db)
    {
        Console.WriteLine("--- Update Account Status ---");
        string accountNumber = ReadRequired("Account Number: ");
        int customerId = ReadChoice("Customer Id: ", 1, int.MaxValue);
        var ownership = db.CustomerAccounts.Find(customerId, accountNumber);

        if (ownership is null)
        {
            Console.WriteLine("This customer-account ownership link was not found.");
            return;
        }

        Console.WriteLine("New Status:");
        Console.WriteLine("1) Active");
        Console.WriteLine("2) Closed");
        ownership.AccountStatus = ReadChoice("Choice: ", 1, 2) == 1
            ? AccountStatus.Active
            : AccountStatus.Closed;
        db.SaveChanges();
        Console.WriteLine("Status updated to " + ownership.AccountStatus + ".");
    }

    private static void RemoveAccountFromCustomer(AppDbContext db)
    {
        Console.WriteLine("--- Remove Account From Customer ---");
        string accountNumber = ReadRequired("Account Number: ");
        int customerId = ReadChoice("Customer Id: ", 1, int.MaxValue);
        var ownership = db.CustomerAccounts.Find(customerId, accountNumber);

        if (ownership is null)
        {
            Console.WriteLine("This customer-account ownership link was not found.");
            return;
        }

        bool hasOtherOwners = db.CustomerAccounts.Any(x =>
            x.AccountNumber == accountNumber && x.CustomerId != customerId);
        db.CustomerAccounts.Remove(ownership);

        if (!hasOtherOwners)
        {
            var account = db.Accounts.Find(accountNumber);
            if (account is not null)
                db.Accounts.Remove(account);
        }

        db.SaveChanges();
        Console.WriteLine("Ownership link deleted.");
        if (!hasOtherOwners)
            Console.WriteLine($"That was the last owner - account '{accountNumber}' was also removed.");
    }

    private static void ListCustomersWithAccounts(AppDbContext db)
    {
        Console.WriteLine("--- All Customers ---");
        var customers = db.Customers
            .Include(x => x.CustomerAccounts)
                .ThenInclude(x => x.Account)
                    .ThenInclude(x => x.Branch)
            .OrderBy(x => x.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found.");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");
            if (customer.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("   (no accounts)");
                continue;
            }

            foreach (var ownership in customer.CustomerAccounts.OrderBy(x => x.AccountNumber))
            {
                var account = ownership.Account;
                Console.WriteLine($"   {account.AccountNumber,-12} {account.AccountType,-8} Balance: {account.CurrentBalance,12:N2}   {ownership.OwnershipType,-8} {ownership.AccountStatus,-6} @ {account.Branch.Name}");
            }
        }
    }

    private static CustomerType ReadCustomerType()
    {
        Console.WriteLine("Customer Type:");
        Console.WriteLine("1) Individual");
        Console.WriteLine("2) Business");
        return ReadChoice("Choice: ", 1, 2) == 1 ? CustomerType.Individual : CustomerType.Business;
    }

    private static AccountType ReadAccountType()
    {
        Console.WriteLine("Account Type:");
        Console.WriteLine("1) Savings");
        Console.WriteLine("2) Current");
        Console.WriteLine("3) Business");
        return ReadChoice("Choice: ", 1, 3) switch
        {
            1 => AccountType.Savings,
            2 => AccountType.Current,
            _ => AccountType.Business
        };
    }

    private static OwnershipType ReadOwnershipType()
    {
        Console.WriteLine("Ownership Role:");
        Console.WriteLine("1) Primary");
        Console.WriteLine("2) CoHolder");
        return ReadChoice("Choice: ", 1, 2) == 1 ? OwnershipType.Primary : OwnershipType.CoHolder;
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = (Console.ReadLine() ?? "").Trim();
            if (value.Length > 0)
                return value;
            Console.WriteLine("This value is required. Please try again.");
        }
    }

    private static string ReadEmail(string prompt)
    {
        while (true)
        {
            string email = ReadRequired(prompt);
            if (MailAddress.TryCreate(email, out _))
                return email;
            Console.WriteLine("Please enter a valid email address.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date) && date <= DateTime.Today)
                return date.Date;
            Console.WriteLine("Enter a valid date in yyyy-MM-dd format that is not in the future.");
        }
    }

    private static int ReadChoice(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (int.TryParse(input, out int value) && value >= minimum && value <= maximum)
                return value;
            Console.WriteLine($"Please enter a number from {minimum} to {maximum}.");
        }
    }

    private static void PauseForMenu()
    {
        Console.WriteLine();
        Console.Write("Press any key to return to the menu...");
        if (!Console.IsInputRedirected)
            Console.ReadKey(intercept: true);
    }
}
