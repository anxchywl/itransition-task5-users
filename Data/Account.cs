namespace UsersApp.Data;

public class Account
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public bool IsVerified { get; set; }

    public bool IsBlocked { get; set; }

    public DateTime? LastSeen { get; set; }

    // blocking keeps the verified flag so unblock restores the old status
    public string GetStatus()
    {
        if (IsBlocked)
        {
            return "Blocked";
        }
        if (IsVerified)
        {
            return "Active";
        }
        return "Unverified";
    }
}
