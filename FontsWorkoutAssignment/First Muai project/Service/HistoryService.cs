using First_Muai_project.Models;
using System.Linq;

namespace First_Muai_project.Service;

// היסטוריית הבדיקות. כרגע נשמרת בזיכרון, כמו DBMokup
public class HistoryService
{
    private static readonly List<ScanResult> results = new();

    public void Add(ScanResult result) => results.Add(result);

    // רק הבדיקות של המשתמש הנוכחי, מהחדשה לישנה
    public List<ScanResult> GetByUser(string userEmail) =>
        results.Where(result => result.UserEmail == userEmail)
               .OrderByDescending(result => result.CheckedAt)
               .ToList();

    public void Clear(string userEmail) =>
        results.RemoveAll(result => result.UserEmail == userEmail);
}
