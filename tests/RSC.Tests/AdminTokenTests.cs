using RSC.Classes;

namespace RSC.Tests;

public class AdminTokenTests
{
    [Fact]
    public void NewTokenIsValid()
    {
        string token = AdminTokens.Issue();
        Assert.True(AdminTokens.IsValid(token));
    }

    [Fact]
    public void EachLoginGetsADifferentToken()
    {
        Assert.NotEqual(AdminTokens.Issue(), AdminTokens.Issue());
    }

    [Fact]
    public void TokenIsLongAndRandom()
    {
        Assert.Equal(64, AdminTokens.Issue().Length);
    }

    [Fact]
    public void MissingTokenIsRefused()
    {
        Assert.False(AdminTokens.IsValid(null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("made-up-token")]
    public void BlankOrUnknownTokenIsRefused(string token)
    {
        Assert.False(AdminTokens.IsValid(token));
    }

    [Fact]
    public void TokenWorksJustBeforeItExpires()
    {
        DateTime loginTime = DateTime.UtcNow;
        string token = AdminTokens.Issue(loginTime);
        Assert.True(AdminTokens.IsValid(token, loginTime.Add(AdminTokens.Lifetime).AddSeconds(-1)));
    }

    [Fact]
    public void TokenIsRefusedWhenExpired()
    {
        DateTime loginTime = DateTime.UtcNow;
        string token = AdminTokens.Issue(loginTime);
        Assert.False(AdminTokens.IsValid(token, loginTime.Add(AdminTokens.Lifetime)));
    }

    [Fact]
    public void TokenIsRefusedAfterLogout()
    {
        string token = AdminTokens.Issue();
        AdminTokens.Remove(token);
        Assert.False(AdminTokens.IsValid(token));
    }

    [Fact]
    public void LoggingOutOneAdminKeepsTheOtherLoggedIn()
    {
        string first = AdminTokens.Issue();
        string second = AdminTokens.Issue();
        AdminTokens.Remove(first);
        Assert.True(AdminTokens.IsValid(second));
    }
}
