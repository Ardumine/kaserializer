namespace KASerializer.Tests;

public class StringGuidTests
{
    [Fact] public void String_Null()     => Assert.Null(TestBase.RoundTrip<string?>(null));
    [Fact] public void String_Empty()    => Assert.Equal("", TestBase.RoundTrip(""));
    [Fact] public void String_Whitespace() => Assert.Equal("   \t\r\n", TestBase.RoundTrip("   \t\r\n"));
    [Fact] public void String_Unicode()  => Assert.Equal("héllo wörld 日本語", TestBase.RoundTrip("héllo wörld 日本語"));
    [Fact] public void String_NullChars() => Assert.Equal("a\0b\0c", TestBase.RoundTrip("a\0b\0c"));

    [Fact]
    public void String_Long()
    {
        var s = new string('x', 10_000) + "日本語";
        Assert.Equal(s, TestBase.RoundTrip(s));
    }

    [Fact] public void Guid_Random() => Assert.NotEqual(Guid.Empty, TestBase.RoundTrip(Guid.NewGuid()));
    [Fact] public void Guid_Empty()  => Assert.Equal(Guid.Empty, TestBase.RoundTrip(Guid.Empty));
}
