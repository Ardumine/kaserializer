namespace KASerializer.Tests;

public class ClassStructTests
{
    [Fact]
    public void Person_RoundTrip()
    {
        var p = new Person { Name = "Ada", Age = 36, Id = Guid.NewGuid() };
        var back = TestBase.RoundTrip(p);
        Assert.Equal(p.Name, back.Name);
        Assert.Equal(p.Age, back.Age);
        Assert.Equal(p.Id, back.Id);
    }

    [Fact] public void Person_Null() => Assert.Null(TestBase.RoundTrip<Person?>(null));

    [Fact]
    public void BigClass_20Properties()
    {
        var b = new BigClass();
        b.P0 = 0; b.P1 = 1; b.P2 = 2; b.P3 = 3; b.P4 = 4;
        b.P5 = 5; b.P6 = 6; b.P7 = 7; b.P8 = 8; b.P9 = 9;
        b.P10 = 10; b.P11 = 11; b.P12 = 12; b.P13 = 13; b.P14 = 14;
        b.P15 = 15; b.P16 = 16; b.P17 = 17; b.P18 = 18; b.P19 = 19;
        var back = TestBase.RoundTrip(b);
        Assert.Equal(b.P0, back.P0);
        Assert.Equal(b.P10, back.P10);
        Assert.Equal(b.P19, back.P19);
    }

    [Fact]
    public void DeepNesting_5Levels()
    {
        var root = new Level1
        {
            Name = "top",
            Next = new Level2
            {
                Id = 42,
                Next = new Level3
                {
                    Key = Guid.NewGuid(),
                    Next = new Level4
                    {
                        Value = 3.14,
                        Next = new Level5 { Flag = true, Data = new[] { 1, 2, 3 } }
                    }
                }
            }
        };
        var back = TestBase.RoundTrip(root);
        Assert.Equal(root.Name, back.Name);
        Assert.Equal(root.Next!.Id, back.Next!.Id);
        Assert.Equal(root.Next.Next!.Key, back.Next.Next!.Key);
        Assert.Equal(root.Next.Next.Next!.Value, back.Next.Next.Next!.Value);
        Assert.Equal(root.Next.Next.Next.Next!.Flag, back.Next.Next.Next.Next!.Flag);
        Assert.Equal(root.Next.Next.Next.Next.Data, back.Next.Next.Next.Next.Data);
    }

    [Fact]
    public void DeepNesting_WithNullIntermediate()
    {
        var root = new Level1 { Name = "shallow", Next = null };
        var back = TestBase.RoundTrip(root);
        Assert.Equal(root.Name, back.Name);
        Assert.Null(back.Next);
    }

    [Fact]
    public void Polymorphic_Dog()
    {
        var ser = new Serializer();
        using var ms = new MemoryStream();
        ser.Serialize(ms, (Animal)new Dog { Name = "Rex", Breed = "Lab" });
        ms.Position = 0;
        var back = ser.Deserialize<Animal>(ms);
        var d = Assert.IsType<Dog>(back);
        Assert.Equal("Rex", d.Name);
        Assert.Equal("Lab", d.Breed);
    }

    [Fact]
    public void Polymorphic_Cat()
    {
        var ser = new Serializer();
        using var ms = new MemoryStream();
        ser.Serialize(ms, (Animal)new Cat { Name = "Whiskers", Indoor = true });
        ms.Position = 0;
        var back = ser.Deserialize<Animal>(ms);
        var c = Assert.IsType<Cat>(back);
        Assert.Equal("Whiskers", c.Name);
        Assert.True(c.Indoor);
    }

    [Fact]
    public void IgnoreParse_SkipsProperty()
    {
        var h = new Holder { Keep = "kept", SkipMe = "should-not-cross" };
        var back = TestBase.RoundTrip(h);
        Assert.Equal("kept", back.Keep);
        Assert.Equal("default", back.SkipMe);
    }

    [Fact]
    public void IgnoreParse_MultipleSkipped()
    {
        var m = new MultiIgnore { Save = "persist", Temp1 = "x", Temp2 = "y" };
        var back = TestBase.RoundTrip(m);
        Assert.Equal("persist", back.Save);
        Assert.Equal("temp1", back.Temp1);
        Assert.Equal("temp2", back.Temp2);
    }

    [Fact]
    public void PositionalRecord_RoundTrip()
    {
        var p = new Point(3, 4);
        var back = TestBase.RoundTrip(p);
        Assert.Equal(p.X, back.X);
        Assert.Equal(p.Y, back.Y);
    }
}
