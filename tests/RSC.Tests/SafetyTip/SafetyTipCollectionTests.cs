using RSC.Classes;

namespace RSC.Tests;

/// <summary>
/// Database tests for SafetyTipCollection (Add, Update, Delete, GetAll, Find, Filter).
/// These need the local RentalScamChecker database (SQL Server Express) with tblSafetyTip.sql run first.
/// Run only the fast tests with:  dotnet test --filter "Category!=Database"
/// Every test that adds a tip deletes it again, so the test data stays the same.
/// </summary>
[Trait("Category", "Database")]
public class SafetyTipCollectionTests
{
    private readonly SafetyTipCollection _tips = new();

    private static SafetyTip NewTip(string title = "Unit test tip") => new()
    {
        Title = title,
        Description = "This tip was added by a unit test.",
        Category = "Contract",
        Priority = 3,
        IsPublished = false,
        DateAdded = DateTime.Today
    };

    [Fact]
    public void GetAllReturnsTestData()
    {
        Assert.NotEmpty(_tips.GetAll());
    }

    [Fact]
    public void GetAllIsHighestPriorityFirst()
    {
        var list = _tips.GetAll();
        for (int i = 1; i < list.Count; i++)
        {
            Assert.True(list[i - 1].Priority >= list[i].Priority);
        }
    }

    [Fact]
    public void AddThenFindReturnsSameData()
    {
        int id = _tips.Add(NewTip("Added by test"));
        try
        {
            var found = _tips.Find(id);
            Assert.NotNull(found);
            Assert.Equal("Added by test", found!.Title);
            Assert.Equal("This tip was added by a unit test.", found.Description);
            Assert.Equal("Contract", found.Category);
            Assert.Equal(3, found.Priority);
            Assert.False(found.IsPublished);
            Assert.Equal(DateTime.Today, found.DateAdded.Date);
        }
        finally
        {
            _tips.Delete(id);
        }
    }

    [Fact]
    public void AddGivesANewId()
    {
        int first = _tips.Add(NewTip());
        int second = _tips.Add(NewTip());
        try
        {
            Assert.True(first > 0);
            Assert.NotEqual(first, second);
        }
        finally
        {
            _tips.Delete(first);
            _tips.Delete(second);
        }
    }

    [Fact]
    public void FindMissingIdReturnsNull()
    {
        Assert.Null(_tips.Find(-1));
    }

    [Fact]
    public void UpdateChangesData()
    {
        int id = _tips.Add(NewTip());
        try
        {
            var tip = _tips.Find(id)!;
            tip.Title = "Edited by test";
            tip.Priority = 5;
            tip.IsPublished = true;
            _tips.Update(tip);

            var again = _tips.Find(id)!;
            Assert.Equal("Edited by test", again.Title);
            Assert.Equal(5, again.Priority);
            Assert.True(again.IsPublished);
        }
        finally
        {
            _tips.Delete(id);
        }
    }

    [Fact]
    public void DeleteRemovesTip()
    {
        int id = _tips.Add(NewTip());
        _tips.Delete(id);
        Assert.Null(_tips.Find(id));
    }

    [Fact]
    public void FilterByCategory()
    {
        var payment = _tips.Filter("Payment", null);
        Assert.NotEmpty(payment);
        Assert.All(payment, t => Assert.Equal("Payment", t.Category));
    }

    [Fact]
    public void FilterByPublished()
    {
        var hidden = _tips.Filter(null, false);
        Assert.All(hidden, t => Assert.False(t.IsPublished));
    }

    [Fact]
    public void FilterByCategoryAndPublished()
    {
        var list = _tips.Filter("Contact", true);
        Assert.All(list, t =>
        {
            Assert.Equal("Contact", t.Category);
            Assert.True(t.IsPublished);
        });
    }

    [Fact]
    public void FilterWithNoValuesReturnsAll()
    {
        Assert.Equal(_tips.GetAll().Count, _tips.Filter(null, null).Count);
    }

    [Fact]
    public void FilterUnknownCategoryReturnsNothing()
    {
        Assert.Empty(_tips.Filter("NotACategory", null));
    }
}
