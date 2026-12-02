using RSC.Classes;

namespace RSC.Tests;

public class ApiLockTests
{
    [Theory]
    [InlineData("GET", "/api/listings")]
    [InlineData("GET", "/api/riskchecks/3")]
    [InlineData("GET", "/api/riskchecks/pricecheck/2")]
    [InlineData("GET", "/api/pricebenchmarks/cities")]
    [InlineData("GET", "/api/safetytips")]
    [InlineData("OPTIONS", "/api/safetytips")]
    [InlineData("POST", "/api/auth/login")]
    [InlineData("post", "/api/auth/login/")]
    [InlineData("POST", "/swagger/index.html")]
    public void OpenRequestsAreAllowedWithoutLogin(string method, string path)
    {
        Assert.False(ApiLock.NeedsLogin(method, path));
    }

    [Theory]
    [InlineData("POST", "/api/listings")]
    [InlineData("PUT", "/api/listings/1")]
    [InlineData("DELETE", "/api/listings/1")]
    [InlineData("POST", "/api/riskchecks")]
    [InlineData("PUT", "/api/riskchecks/1")]
    [InlineData("DELETE", "/api/riskchecks/1")]
    [InlineData("POST", "/api/pricebenchmarks")]
    [InlineData("PUT", "/api/pricebenchmarks/1")]
    [InlineData("DELETE", "/api/pricebenchmarks/1")]
    [InlineData("POST", "/api/safetytips")]
    [InlineData("PUT", "/api/safetytips/1")]
    [InlineData("DELETE", "/api/safetytips/1")]
    [InlineData("delete", "/API/SafetyTips/1")]
    [InlineData("PATCH", "/api/safetytips/1")]
    [InlineData("POST", "/api/auth/logout")]
    public void ChangingRequestsNeedLogin(string method, string path)
    {
        Assert.True(ApiLock.NeedsLogin(method, path));
    }

    [Fact]
    public void TokenIsReadFromBearerHeader()
    {
        Assert.Equal("ABC123", ApiLock.ReadToken("Bearer ABC123"));
    }

    [Fact]
    public void NoHeaderGivesNoToken()
    {
        Assert.Null(ApiLock.ReadToken(null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Bearer ")]
    [InlineData("Basic ABC123")]
    [InlineData("ABC123")]
    public void WrongHeaderGivesNoToken(string header)
    {
        Assert.Null(ApiLock.ReadToken(header));
    }
}
