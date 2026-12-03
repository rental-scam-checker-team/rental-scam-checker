using RSC.Classes;

namespace RSC.Tests;

/// <summary>
/// Database tests for ListingCollection and Listing.Find (owner: Aman Paudel).
/// Jira: RSC-18 to RSC-24. They check that my stored procedures really work in SQL Server.
///
/// They need the local RentalScamChecker database with my tblListing test data (ListingId 1-10),
/// and Guru's tblRiskCheck test data for the Delete test.
/// Run only these:          dotnet test --filter "FullyQualifiedName~ListingDatabaseTests"
/// Skip all database tests: dotnet test --filter "Category!=Database"
///
/// Every test that adds a listing deletes it again, so the test data stays the same.
/// </summary>
[Trait("Category", "Database")]
public class ListingDatabaseTests
{
    private readonly ListingCollection _listings = new(DbSettings.ConnectionString);

    // A valid listing used by the tests that add data
    private static Listing NewListing(decimal rent = 6500m) => new()
    {
        Address = "Unit test vej 1, 2. th.",
        Area = "Copenhagen",
        MonthlyRent = rent,
        SizeM2 = 45,
        PostedDate = DateTime.Today,
        Furnished = true
    };

    // ---------- List (RSC-21) ----------

    [Fact]
    public void ListReturnsTestData()
    {
        Assert.NotEmpty(_listings.GetAll());
    }

    [Fact]
    public void ListIsNewestFirst()
    {
        var list = _listings.GetAll();
        for (int i = 1; i < list.Count; i++)
        {
            Assert.True(list[i - 1].PostedDate >= list[i].PostedDate);
        }
    }

    // ---------- Add (RSC-18) and Find (RSC-22) ----------

    [Fact]
    public void AddThenFindReturnsSameData()
    {
        int id = _listings.Add(NewListing(7250.50m));
        try
        {
            var found = _listings.Find(id);
            Assert.NotNull(found);
            Assert.Equal(id, found!.ListingId);
            Assert.Equal("Unit test vej 1, 2. th.", found.Address);
            Assert.Equal("Copenhagen", found.Area);
            Assert.Equal(7250.50m, found.MonthlyRent);
            Assert.Equal(45, found.SizeM2);
            Assert.Equal(DateTime.Today, found.PostedDate);
            Assert.True(found.Furnished);
        }
        finally
        {
            _listings.Delete(id);
        }
    }

    [Fact]
    public void AddGivesEachListingANewId()
    {
        int first = _listings.Add(NewListing());
        int second = _listings.Add(NewListing());
        try
        {
            Assert.True(first > 0);
            Assert.NotEqual(first, second);
        }
        finally
        {
            _listings.Delete(first);
            _listings.Delete(second);
        }
    }

    [Fact]
    public void FindListingInTestData()
    {
        var listing = new Listing(DbSettings.ConnectionString);
        Assert.True(listing.Find(5));
        Assert.Equal("Aarhus", listing.Area);
    }

    [Fact]
    public void FindMissingListingReturnsNull()
    {
        Assert.Null(_listings.Find(999999));
    }

    // ---------- Edit (RSC-19) ----------

    [Fact]
    public void UpdateChangesTheListing()
    {
        int id = _listings.Add(NewListing(6500m));
        try
        {
            var changed = NewListing(6800m);
            changed.ListingId = id;
            changed.Furnished = false;

            Assert.True(_listings.Update(changed));

            var found = _listings.Find(id);
            Assert.Equal(6800m, found!.MonthlyRent);
            Assert.False(found.Furnished);
        }
        finally
        {
            _listings.Delete(id);
        }
    }

    [Fact]
    public void UpdateMissingListingReturnsFalse()
    {
        var missing = NewListing();
        missing.ListingId = 999999;
        Assert.False(_listings.Update(missing));
    }

    // ---------- Delete (RSC-20) ----------

    [Fact]
    public void DeleteRemovesTheListing()
    {
        int id = _listings.Add(NewListing());

        Assert.Equal(ListingCollection.DeleteResult.Deleted, _listings.DeleteWithReason(id));
        Assert.Null(_listings.Find(id));
    }

    [Fact]
    public void DeleteMissingListingReturnsNotFound()
    {
        Assert.Equal(ListingCollection.DeleteResult.NotFound, _listings.DeleteWithReason(999999));
    }

    [Fact]
    public void DeleteListingWithRiskChecksIsRefused()
    {
        // Listing 2 has a risk check in Guru's test data, so it must not be deleted
        Assert.Equal(ListingCollection.DeleteResult.HasRiskChecks, _listings.DeleteWithReason(2));
        Assert.NotNull(_listings.Find(2));
    }

    // ---------- Filter (RSC-23) ----------

    [Fact]
    public void FilterByCityOnlyReturnsThatCity()
    {
        var result = _listings.Filter("Aarhus", null, null, null);
        Assert.NotEmpty(result);
        Assert.All(result, l => Assert.Equal("Aarhus", l.Area));
    }

    [Fact]
    public void FilterByRentRangeStaysInsideTheRange()
    {
        var result = _listings.Filter(null, 3000m, 8000m, null);
        Assert.NotEmpty(result);
        Assert.All(result, l => Assert.InRange(l.MonthlyRent, 3000m, 8000m));
    }

    [Fact]
    public void FilterFurnishedOnlyReturnsFurnished()
    {
        var result = _listings.Filter(null, null, null, true);
        Assert.NotEmpty(result);
        Assert.All(result, l => Assert.True(l.Furnished));
    }

    [Fact]
    public void FilterWithNoValuesReturnsEverything()
    {
        Assert.Equal(_listings.GetAll().Count, _listings.Filter(null, null, null, null).Count);
    }
}
