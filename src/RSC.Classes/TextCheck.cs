namespace RSC.Classes;

/// <summary>
/// The result of scanning a piece of advert text for known rental-scam phrases.
/// </summary>
public class TextCheckResult
{
    public List<string> MatchedPhrases { get; set; } = new();

    /// <summary>Score the text alone suggests (0-100). The reviewer can raise it for other warning signs.</summary>
    public int SuggestedScore { get; set; }

    /// <summary>Text to put in the Flags field.</summary>
    public string Flag { get; set; } = "";
}

/// <summary>
/// Text check (RSC-32 / REQ-20): scans a rental advert for phrases that are common in scams,
/// for example asking for a deposit before a viewing or payment by Western Union.
/// Owner: Guru Prasad Kandel. Part of the Risk checks component.
/// This is a simple keyword check; a future version could use a trained model.
/// </summary>
public static class TextCheck
{
    /// <summary>Known rental-scam phrases, all lower case so the match can ignore capitals.</summary>
    public static readonly string[] ScamPhrases =
    {
        "deposit before viewing", "pay before viewing", "payment before viewing",
        "i am abroad", "i'm abroad", "currently abroad", "out of the country",
        "western union", "moneygram", "wire transfer", "bank transfer only",
        "bitcoin", "crypto", "gift card",
        "send the keys", "keys by post", "keys will be sent", "agent will hold the keys",
        "no viewing", "cannot show the flat", "viewing not possible",
        "urgent", "first come first served", "act fast",
        "god bless", "god fearing", "trust in god",
        "pay the rent first", "transfer the money first", "secure the flat"
    };

    public const int NoMatchScore = 10;   // nothing suspicious found
    public const int PerMatch = 25;       // points added for each phrase found
    public const int MaxScore = 90;       // a text check alone never gives more than High

    /// <summary>
    /// Scans the text and suggests a score. Case is ignored.
    /// </summary>
    public static TextCheckResult Scan(string? text)
    {
        var result = new TextCheckResult();

        if (string.IsNullOrWhiteSpace(text))
        {
            result.SuggestedScore = NoMatchScore;
            result.Flag = "No text to check";
            return result;
        }

        string lower = text.ToLowerInvariant();
        foreach (string phrase in ScamPhrases)
        {
            if (lower.Contains(phrase))
            {
                result.MatchedPhrases.Add(phrase);
            }
        }

        if (result.MatchedPhrases.Count == 0)
        {
            result.SuggestedScore = NoMatchScore;
            result.Flag = "No known scam phrases found in the text";
        }
        else
        {
            result.SuggestedScore = Math.Min(MaxScore, result.MatchedPhrases.Count * PerMatch);
            result.Flag = $"Found {result.MatchedPhrases.Count} scam phrase(s): " + string.Join("; ", result.MatchedPhrases);
        }

        return result;
    }
}
