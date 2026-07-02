namespace KASerializer.Tests;

public class NullableTests
{
    [Fact] public void Person_Null()               => Assert.Null(TestBase.RoundTrip<Person?>(null));
    [Fact] public void Person_Value()              => Assert.Equal("Ada", TestBase.RoundTrip<Person?>(new Person { Name = "Ada", Age = 1 })!.Name);
    [Fact] public void String_Null()               => Assert.Null(TestBase.RoundTrip<string?>(null));
    [Fact] public void String_Value()              => Assert.Equal("hello", TestBase.RoundTrip<string?>("hello"));
    [Fact] public void IntArray_Null()             => Assert.Null(TestBase.RoundTrip<int[]?>(null));
    [Fact] public void IntArray_Value()            => Assert.Equal(new[] { 1, 2, 3 }, TestBase.RoundTrip<int[]?>(new[] { 1, 2, 3 }));
    [Fact] public void IntList_Null()              => Assert.Null(TestBase.RoundTrip<List<int>?>(null));
    [Fact] public void Dict_Null()                 => Assert.Null(TestBase.RoundTrip<Dictionary<string, int>?>(null));
    [Fact] public void DeepNested_NullInner()      => Assert.Null(TestBase.RoundTrip<Outer?>(new Outer { Id = 7, Inner = null })!.Inner);
}
