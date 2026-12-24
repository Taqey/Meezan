namespace Meezan.Application.Common.Text;

/// <summary>Finds in a note that a stock is overseen by a Shariah board or committee; the two count as the same.</summary>
public static class ShariahBoardDetector
{
    public static bool IsBoardNote(string? note) =>
        !string.IsNullOrWhiteSpace(note) && ((note.Contains("لجنة") && note.Contains("شرعية")) || note.Contains("هيئة رقابة شرعية"));
}
