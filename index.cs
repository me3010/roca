//  violate SRP
public class UserManager
{
    public string Name { get; set; }
    public string Email { get; set; }

    public void SaveUser()
    {
        Console.WriteLine("User saved to database.");
    }

    public void PrintUser()
    {
        Console.WriteLine($"Name: {Name}, Email: {Email}");
    }

    public void SendEmail()
    {
        Console.WriteLine("Email sent successfully!");
    }
}
// //////////////////////////////////////////////////////////////////////////////////////
// corrected code SRP

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
}

public class UserRepository
{
    public void Save(User user)
    {
        Console.WriteLine("User saved to database.");
    }
}

public class UserPrinter
{
    public void Print(User user)
    {
        Console.WriteLine($"Name: {user.Name}, Email: {user.Email}");
    }
}

public class EmailService
{
    public void SendEmail(User user)
    {
        Console.WriteLine("Email sent successfully!");
    }
}

