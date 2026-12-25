namespace First_Muai_project.Models;

// תוצאה של בדיקת הודעה אחת. נשמרת בהיסטוריה ומועברת למסך התוצאה
public class ScanResult
{
    private const int ShortTextLength = 30;

    public string UserEmail { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public DateTime CheckedAt { get; set; } = DateTime.Now;
    public int Score { get; set; }
    public RiskLevel Risk { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public List<string> Warnings { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();

    // תכונות לתצוגה בלבד (מחושבות)
    public string DateText => CheckedAt.ToString("dd/MM/yyyy");

    public string ShortText
    {
        get
        {
            string oneLine = MessageText.Replace("\r", " ").Replace("\n", " ").Trim();
            return oneLine.Length <= ShortTextLength
                ? oneLine
                : oneLine.Substring(0, ShortTextLength) + "…";
        }
    }

    public string RiskName => Risk switch
    {
        RiskLevel.High => "גבוהה",
        RiskLevel.Medium => "בינונית",
        _ => "נמוכה"
    };

    public string RiskText => $"סיכון: {RiskName}";

    public Color RiskColor => Risk switch
    {
        RiskLevel.High => Color.FromArgb("#B42318"),
        RiskLevel.Medium => Color.FromArgb("#9A5B00"),
        _ => Color.FromArgb("#1E7B34")
    };
}
