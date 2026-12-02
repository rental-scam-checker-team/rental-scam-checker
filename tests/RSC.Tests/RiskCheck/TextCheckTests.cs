using System.Linq;
using RSC.Classes;
using Xunit;

namespace RSC.Tests.RiskCheckTests;

/// <summary>
/// Tests for the text check (RSC-32): scanning advert text for known scam phrases.
/// </summary>
public class TextCheckTests
{
    [Fact]
    public void NullTextGivesNormalScore()
    {
        var r = TextCheck.Scan(null);
        Assert.Empty(r.MatchedPhrases);
        Assert.Equal(TextCheck.NoMatchScore, r.SuggestedScore);
    }

    [Fact]
    public void EmptyTextGivesNormalScore()
    {
        var r = TextCheck.Scan("");
        Assert.Equal(TextCheck.NoMatchScore, r.SuggestedScore);
        Assert.Contains("No text", r.Flag);
    }

    [Fact]
    public void WhitespaceTextGivesNormalScore() =>
        Assert.Equal(TextCheck.NoMatchScore, TextCheck.Scan("   ").SuggestedScore);

    [Fact]
    public void CleanTextHasNoMatches()
    {
        var r = TextCheck.Scan("Bright 2-room flat near the station, viewing on Saturday, normal deposit.");
        Assert.Empty(r.MatchedPhrases);
        Assert.Equal(TextCheck.NoMatchScore, r.SuggestedScore);
    }

    [Fact]
    public void OnePhraseScoresPerMatch()
    {
        var r = TextCheck.Scan("Please pay the deposit before viewing the flat.");
        Assert.Single(r.MatchedPhrases);
        Assert.Equal(TextCheck.PerMatch, r.SuggestedScore);
        Assert.Contains("deposit before viewing", r.MatchedPhrases);
    }

    [Fact]
    public void TwoPhrasesScoreDouble()
    {
        var r = TextCheck.Scan("I am abroad, so pay by Western Union to secure the flat.");
        Assert.True(r.MatchedPhrases.Count >= 2);
        Assert.True(r.SuggestedScore >= TextCheck.PerMatch * 2);
    }

    [Fact]
    public void ManyPhrasesAreCappedAtMax()
    {
        var r = TextCheck.Scan("I am abroad. Pay by Western Union or MoneyGram or bitcoin. " +
                               "No viewing, keys by post, urgent, first come first served, god bless.");
        Assert.Equal(TextCheck.MaxScore, r.SuggestedScore);
    }

    [Fact]
    public void MatchIgnoresCapitals()
    {
        var r = TextCheck.Scan("PAY BY WESTERN UNION");
        Assert.Contains("western union", r.MatchedPhrases);
    }

    [Fact]
    public void FlagListsTheMatches()
    {
        var r = TextCheck.Scan("Wire transfer only, I'm abroad.");
        Assert.Contains("scam phrase", r.Flag);
        Assert.Contains("wire transfer", r.Flag);
    }
}
