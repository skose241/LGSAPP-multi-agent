namespace LGSApp.Tests;

public class TestDatabaseCleanupTests
{
    private const string Name = "LGSApp_Test_1e610f4faea74ac19deec8a94ef84fe2";

    [Theory]
    [InlineData(Name, 60, 0, true)]
    [InlineData(Name, 59, 0, false)]
    [InlineData(Name, 600, 1, false)]
    [InlineData("LGSApp", 600, 0, false)]
    [InlineData("LGSApp_Demo", 600, 0, false)]
    [InlineData("LGSApp_E2E", 600, 0, false)]
    [InlineData("LGSApp_Test_yedek", 600, 0, false)]
    [InlineData(Name + "_yedek", 600, 0, false)]
    public void Only_old_unused_test_databases_are_stale(string name, int minutes, int sessions, bool expected) =>
        Assert.Equal(expected, TestDatabase.IsStale(name, TimeSpan.FromMinutes(minutes), sessions));

    [Fact]
    public void Generated_names_match_the_cleanup_pattern() =>
        Assert.True(TestDatabase.IsStale(TestDatabase.NewName(), TimeSpan.FromHours(2), 0));
}
