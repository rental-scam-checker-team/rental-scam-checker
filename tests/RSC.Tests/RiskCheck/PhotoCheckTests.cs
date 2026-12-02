using RSC.Classes;
using Xunit;

namespace RSC.Tests.RiskCheckTests;

public class PhotoCheckTests
{
    [Fact]
    public void NullReferenceGivesCleanScore()
    {
        var r = PhotoCheck.Check(null);
        Assert.False(r.IsReused);
        Assert.Equal(PhotoCheck.CleanScore, r.SuggestedScore);
    }

    [Fact]
    public void EmptyReferenceGivesCleanScore()
    {
        var r = PhotoCheck.Check("");
        Assert.Equal(PhotoCheck.CleanScore, r.SuggestedScore);
        Assert.Contains("No photo", r.Flag);
    }

    [Fact]
    public void UnknownPhotoIsNotReused()
    {
        var r = PhotoCheck.Check("https://images.example.com/my-own-photo.jpg");
        Assert.False(r.IsReused);
        Assert.Equal(PhotoCheck.CleanScore, r.SuggestedScore);
    }

    [Fact]
    public void KnownReusedPhotoIsFlagged()
    {
        var r = PhotoCheck.Check("https://images.example.com/flat-reused-1.jpg");
        Assert.True(r.IsReused);
        Assert.Equal(PhotoCheck.ReusedScore, r.SuggestedScore);
        Assert.Contains("reused", r.Flag);
    }

    [Fact]
    public void KnownReusedHashIsFlagged()
    {
        var r = PhotoCheck.Check("a1b2c3d4e5f6");
        Assert.True(r.IsReused);
        Assert.Equal(PhotoCheck.ReusedScore, r.SuggestedScore);
    }

    [Fact]
    public void MatchIgnoresCapitalsAndSpacing()
    {
        var r = PhotoCheck.Check("  A1B2C3D4E5F6  ");
        Assert.True(r.IsReused);
    }
}
