using First_Muai_project.Models;
using System.Linq;
using System.Text.RegularExpressions;

namespace First_Muai_project.Service;

// ניתוח הודעה לפי כללים: כל כלל שנתפס מוסיף ניקוד, והניקוד קובע את רמת הסיכון
public class RuleAnalyzer : IMessageAnalyzer
{
    private const int HighScore = 5;
    private const int MediumScore = 2;
    private const int LinkWeight = 2;

    // אתרים רשמיים שקישור אליהם לא נחשב חשוד
    private static readonly List<string> trustedSites = new()
    {
        "gov.il", "israelpost.co.il", "bankhapoalim.co.il", "leumi.co.il"
    };

    private static readonly List<ScamRule> rules = new()
    {
        new ScamRule
        {
            Warning = "לחץ זמן",
            Weight = 2,
            Recommendation = "לא למהר. גוף אמיתי לא דורש תגובה תוך דקות",
            Keywords = new() { "תוך 24 שעות", "תוך שעה", "דחוף", "מיידי", "הזדמנות אחרונה",
                               "urgent", "immediately", "within 24 hours" }
        },
        new ScamRule
        {
            Warning = "דרישה לתשלום",
            Weight = 2,
            Recommendation = "לא להזין פרטי תשלום",
            Keywords = new() { "לשלם", "תשלום", "שלמו", "כרטיס אשראי", "פרטי אשראי", "ביטקוין",
                               "payment", "pay now", "credit card", "gift card" }
        },
        new ScamRule
        {
            Warning = "בקשה לפרטים אישיים",
            Weight = 3,
            Recommendation = "לא למסור סיסמה, קוד אימות או תעודת זהות",
            Keywords = new() { "סיסמה", "סיסמא", "קוד אימות", "קוד האימות", "תעודת זהות",
                               "פרטי חשבון", "cvv", "password", "verification code" }
        },
        new ScamRule
        {
            Warning = "הבטחה לפרס או למתנה",
            Weight = 3,
            Recommendation = "לא להשיב. לא זוכים בהגרלה שלא השתתפתם בה",
            Keywords = new() { "זכית", "זכייה", "הגרלה", "שובר מתנה", "מתנה חינם",
                               "you won", "winner", "free gift" }
        },
        new ScamRule
        {
            Warning = "איום בחסימה או בקנס",
            Weight = 2,
            Recommendation = "לבדוק את מצב החשבון רק דרך האפליקציה הרשמית",
            Keywords = new() { "ייחסם", "יחסם", "נחסם", "תיחסם", "יוקפא", "הליך משפטי", "קנס",
                               "suspended", "blocked" }
        },
        new ScamRule
        {
            Warning = "טענה שמדובר במספר חדש של אדם מוכר",
            Weight = 3,
            Recommendation = "להתקשר לאדם במספר הישן ולוודא שזה הוא",
            Keywords = new() { "המספר החדש שלי", "החלפתי מספר", "new number" }
        },
        new ScamRule
        {
            Warning = "הודעה בשם גוף מוכר",
            Weight = 1,
            Recommendation = "לבדוק באתר או באפליקציה הרשמיים",
            Keywords = new() { "דואר ישראל", "החבילה שלך", "הבנק", "בנק ", "ביטוח לאומי", "רשות המסים",
                               "your package", "your account" }
        }
    };

    public async Task<ScanResult> AnalyzeAsync(string message, CancellationToken token)
    {
        // השהיה קצרה כדי שמסך "מנתח את ההודעה" ייראה. ניתוח AI ייקח זמן אמיתי
        await Task.Delay(800, token);
        return Analyze(message);
    }

    public ScanResult Analyze(string message)
    {
        // Where - רק הכללים שלפחות אחת ממילות המפתח שלהם מופיעה בהודעה
        List<ScamRule> foundRules = rules
            .Where(rule => rule.Keywords.Any(word =>
                message.Contains(word, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (HasUnknownLink(message))
        {
            foundRules.Add(new ScamRule
            {
                Warning = "קישור לא מוכר",
                Weight = LinkWeight,
                Recommendation = "לא ללחוץ על הקישור"
            });
        }

        int score = foundRules.Sum(rule => rule.Weight);
        RiskLevel risk = GetRiskLevel(score);

        return new ScanResult
        {
            MessageText = message.Trim(),
            Score = score,
            Risk = risk,
            Explanation = GetExplanation(risk),
            Warnings = foundRules.OrderByDescending(rule => rule.Weight).Select(rule => rule.Warning).ToList(),
            Recommendations = GetRecommendations(foundRules)
        };
    }

    private static RiskLevel GetRiskLevel(int score)
    {
        if (score >= HighScore) return RiskLevel.High;
        if (score >= MediumScore) return RiskLevel.Medium;
        return RiskLevel.Low;
    }

    private static string GetExplanation(RiskLevel risk) => risk switch
    {
        RiskLevel.High => "נמצאו בהודעה כמה סימנים שאופייניים להונאה. מומלץ לא לפעול לפיה.",
        RiskLevel.Medium => "יש בהודעה סימן שמצריך זהירות. כדאי לוודא מי השולח לפני שממשיכים.",
        _ => "לא נמצאו סימנים מספיקים להונאה, אבל תמיד כדאי לוודא שמכירים את השולח."
    };

    private static List<string> GetRecommendations(List<ScamRule> foundRules)
    {
        if (foundRules.Count == 0)
            return new List<string> { "אם משהו מרגיש לא נכון, לפנות לשולח בדרך אחרת" };

        return foundRules.Select(rule => rule.Recommendation).Distinct().ToList();
    }

    private static bool HasUnknownLink(string message)
    {
        MatchCollection links = Regex.Matches(message, @"(https?://|www\.)[^\s]+", RegexOptions.IgnoreCase);
        return links.Any(link => !IsTrusted(link.Value));
    }

    // בודקים את שם האתר עצמו, כדי ש-gov.il.fake.com לא ייחשב אתר רשמי
    private static bool IsTrusted(string link)
    {
        if (!link.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            link = "https://" + link;

        if (!Uri.TryCreate(link, UriKind.Absolute, out Uri? uri))
            return false;

        string host = uri.Host.ToLower();
        return trustedSites.Any(site => host == site || host.EndsWith("." + site));
    }
}
