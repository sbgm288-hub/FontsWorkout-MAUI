using First_Muai_project.Models;
using System.Linq;

namespace First_Muai_project.Service;

// מחלקה המדמה מסד נתונים
public class DBMokup
{
    // static - הרשימה משותפת לכל המסכים, כך שמי שנרשם יכול גם להתחבר
    private static readonly List<User> _users = new()
    {
        new User { FirstName = "Admin", UserEmail = "admin@mail.com", UserPassword = "admin", IsAdmin = true },
        new User { FirstName = "User1", UserEmail = "user1@mail.com", UserPassword = "pass1" },
        new User { FirstName = "User2", UserEmail = "user2@mail.com", UserPassword = "pass2" }
    };

    public bool IsExist(string uEmail, string uPass)
    {
        return _users.Any(user => IsSameEmail(user, uEmail) && user.UserPassword == uPass);
    }

    // מחזירה את המשתמש, או null אם הפרטים לא נכונים
    public User? GetUser(string uEmail, string uPass)
    {
        return _users.FirstOrDefault(user => IsSameEmail(user, uEmail) && user.UserPassword == uPass);
    }

    // מוסיפה משתמש חדש. מחזירה false אם האימייל כבר רשום
    public bool AddUser(User newUser)
    {
        if (_users.Any(user => IsSameEmail(user, newUser.UserEmail)))
            return false;

        _users.Add(newUser);
        return true;
    }

    // אימייל לא תלוי באותיות גדולות\קטנות
    private static bool IsSameEmail(User user, string email) =>
        string.Equals(user.UserEmail, email.Trim(), StringComparison.OrdinalIgnoreCase);
}
