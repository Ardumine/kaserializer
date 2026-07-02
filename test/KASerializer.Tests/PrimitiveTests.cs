namespace KASerializer.Tests;

public class PrimitiveTests
{
    [Fact] public void Int_MaxValue() => Assert.Equal(int.MaxValue, TestBase.RoundTrip(int.MaxValue));
    [Fact] public void Int_MinValue() => Assert.Equal(int.MinValue, TestBase.RoundTrip(int.MinValue));
    [Fact] public void Int_Zero()     => Assert.Equal(0, TestBase.RoundTrip(0));

    [Fact] public void Long_MaxValue() => Assert.Equal(long.MaxValue, TestBase.RoundTrip(long.MaxValue));
    [Fact] public void Long_MinValue() => Assert.Equal(long.MinValue, TestBase.RoundTrip(long.MinValue));

    [Fact] public void Short_MaxValue() => Assert.Equal(short.MaxValue, TestBase.RoundTrip(short.MaxValue));
    [Fact] public void Short_MinValue() => Assert.Equal(short.MinValue, TestBase.RoundTrip(short.MinValue));

    [Fact] public void Byte_MaxValue() => Assert.Equal(byte.MaxValue, TestBase.RoundTrip(byte.MaxValue));
    [Fact] public void Byte_MinValue() => Assert.Equal(byte.MinValue, TestBase.RoundTrip(byte.MinValue));

    [Fact] public void Float_NaN()           => Assert.True(float.IsNaN(TestBase.RoundTrip(float.NaN)));
    [Fact] public void Float_PositiveInf()   => Assert.True(float.IsPositiveInfinity(TestBase.RoundTrip(float.PositiveInfinity)));
    [Fact] public void Float_NegativeInf()   => Assert.True(float.IsNegativeInfinity(TestBase.RoundTrip(float.NegativeInfinity)));

    [Fact] public void Double_NaN()          => Assert.True(double.IsNaN(TestBase.RoundTrip(double.NaN)));
    [Fact] public void Double_PositiveInf()  => Assert.True(double.IsPositiveInfinity(TestBase.RoundTrip(double.PositiveInfinity)));
    [Fact] public void Double_NegativeInf()  => Assert.True(double.IsNegativeInfinity(TestBase.RoundTrip(double.NegativeInfinity)));

    [Fact] public void Bool_True()  => Assert.True(TestBase.RoundTrip(true));
    [Fact] public void Bool_False() => Assert.False(TestBase.RoundTrip(false));

    [Fact] public void Enum_ExplicitValue() => Assert.Equal(ByteEnum.Gamma, TestBase.RoundTrip(ByteEnum.Gamma));

    [Fact]
    public void Enum_Flags()
    {
        var val = FlagsEnum.Read | FlagsEnum.Write;
        var back = TestBase.RoundTrip(val);
        Assert.Equal(val, back);
    }

    [Fact]
    public void UnmanagedStruct_RoundTrip()
    {
        var v = new Vec(1.5f, -2.5f, 7);
        var back = TestBase.RoundTrip(v);
        Assert.Equal(v.X, back.X);
        Assert.Equal(v.Y, back.Y);
        Assert.Equal(v.Z, back.Z);
    }
}
