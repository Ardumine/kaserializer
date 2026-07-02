namespace KASerializer.Tests;

public class CollectionTests
{
    [Fact]
    public void IntArray_Empty()
    {
        var back = TestBase.RoundTrip(Array.Empty<int>());
        Assert.Empty(back);
    }

    [Fact]
    public void IntArray_Values()
    {
        var arr = new[] { 1, 2, 3, 4, 5 };
        Assert.Equal(arr, TestBase.RoundTrip(arr));
    }

    [Fact]
    public void StringArray_WithNulls()
    {
        var arr = new string?[] { "a", null, "c", null };
        var back = TestBase.RoundTrip(arr);
        Assert.Equal(arr, back);
    }

    [Fact]
    public void ByteArray_Large()
    {
        var arr = new byte[256];
        for (int i = 0; i < 256; i++) arr[i] = (byte)i;
        Assert.Equal(arr, TestBase.RoundTrip(arr));
    }

    [Fact]
    public void IntList_Empty()
    {
        var back = TestBase.RoundTrip(new List<int>());
        Assert.Empty(back);
    }

    [Fact]
    public void IntList_Values()
    {
        var list = new List<int> { 10, 20, 30 };
        Assert.Equal(list, TestBase.RoundTrip(list));
    }

    [Fact]
    public void StringList_WithNulls()
    {
        var list = new List<string?> { "x", null, "z" };
        Assert.Equal(list, TestBase.RoundTrip(list));
    }

    [Fact]
    public void Dict_Empty()
    {
        var back = TestBase.RoundTrip(new Dictionary<string, int>());
        Assert.Empty(back);
    }

    [Fact]
    public void Dict_StringInt()
    {
        var d = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        var back = TestBase.RoundTrip(d);
        Assert.Equal(d.Count, back.Count);
        foreach (var kv in d) Assert.Equal(kv.Value, back[kv.Key]);
    }

    [Fact]
    public void Dict_IntString()
    {
        var d = new Dictionary<int, string> { [1] = "one", [2] = "two" };
        var back = TestBase.RoundTrip(d);
        Assert.Equal(d.Count, back.Count);
        foreach (var kv in d) Assert.Equal(kv.Value, back[kv.Key]);
    }
}
