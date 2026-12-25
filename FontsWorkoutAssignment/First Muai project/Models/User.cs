namespace First_Muai_project.Models;

public class User
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
}
