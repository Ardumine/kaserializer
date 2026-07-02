namespace KASerializer.Tests;

public class StressTests
{
    [Fact]
    public void LargeFloatArray_1M()
    {
        var arr = new float[1_000_000];
        for (int i = 0; i < arr.Length; i++) arr[i] = (float)i * 0.5f;
        var back = TestBase.RoundTrip(arr);
        Assert.Equal(arr, back);
    }

    [Fact]
    public void LargeIntArray_100k()
    {
        var arr = Enumerable.Range(0, 100_000).ToArray();
        var back = TestBase.RoundTrip(arr);
        Assert.Equal(arr, back);
    }

    [Fact]
    public void LargeString_1MB()
    {
        var s = new string('A', 1_000_000);
        var back = TestBase.RoundTrip(s);
        Assert.Equal(s, back);
    }

    [Fact]
    public void RepeatedSerialization_10k()
    {
        var ser = new Serializer();
        var input = new Person { Name = "loop", Age = 1, Id = Guid.NewGuid() };

        for (int i = 0; i < 10_000; i++)
        {
            using var ms = new MemoryStream();
            ser.Serialize(ms, input);
            ms.Position = 0;
            var back = ser.Deserialize<Person>(ms);
            Assert.Equal(input.Name, back.Name);
            Assert.Equal(input.Age, back.Age);
            Assert.Equal(input.Id, back.Id);
        }
    }

    [Fact]
    public void DeepNestedClass_10Levels_Serialization()
    {
        var ser = new Serializer();
        var root = BuildDeep(10);
        using var ms = new MemoryStream();
        ser.Serialize(ms, root);
        ms.Position = 0;
        var back = ser.Deserialize<DeepNode>(ms);

        var a = root;
        var b = back;
        int depth = 0;
        while (a != null && b != null)
        {
            Assert.Equal(a.Value, b.Value);
            a = a.Child;
            b = b.Child;
            depth++;
        }
        Assert.Equal(10, depth);
    }

    static DeepNode BuildDeep(int levels)
    {
        DeepNode? head = null;
        for (int i = levels - 1; i >= 0; i--)
        {
            head = new DeepNode { Value = i, Child = head };
        }
        return head!;
    }
}

class DeepNode
{
    public int Value { get; set; }
    public DeepNode? Child { get; set; }
}
