using First_Muai_project.Models;

namespace First_Muai_project.Service;

// ממשק לניתוח הודעה. היום הוא ממומש על ידי כללים (RuleAnalyzer),
// ובהמשך אפשר להוסיף מחלקה שמשתמשת ב-AI בלי לשנות את המסכים
public interface IMessageAnalyzer
{
    Task<ScanResult> AnalyzeAsync(string message, CancellationToken token);
}
