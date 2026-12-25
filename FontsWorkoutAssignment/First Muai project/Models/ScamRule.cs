namespace First_Muai_project.Models;

// כלל זיהוי אחד: אם אחת ממילות המפתח מופיעה בהודעה, הכלל "נתפס"
public class ScamRule
{
    public string Warning { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public int Weight { get; set; }
    public List<string> Keywords { get; set; } = new();
}
