using CompanyResourcesManager.Sync;

namespace CompanyResourcesManager.Tests;

public class SyncConflictDetectorTests
{
    [Fact]
    public void DetectConflict_ReturnsNull_WhenDataIsIdentical()
    {
        const string json = """{"Id":1,"Name":"Laptop"}""";

        var detector = new SyncConflictDetector();

        var result = detector.DetectConflict(1, json, json);

        Assert.Null(result);
    }
    [Fact]
    public void DetectConflict_ReturnsConflict_WhenDataIsDifferent()
    {
        const string localData = """{"Id":1,"Name":"Laptop"}""";
        const string remoteData = """{"Id":1,"Name":"Monitor"}""";

        var detector = new SyncConflictDetector();

        var result = detector.DetectConflict(1, localData, remoteData);

        Assert.NotNull(result);
        Assert.Equal(1, result.DeviceId);
        Assert.Equal(localData, result.LocalData);
        Assert.Equal(remoteData, result.RemoteData);
        Assert.Equal("Pending", result.Resolution);
    }
}