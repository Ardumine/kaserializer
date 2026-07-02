using KASerializer;

namespace KASerializer.Tests;

public static class TestBase
{
    public static T RoundTrip<T>(T? input, Serializer? ser = null)
    {
        ser ??= new Serializer();
        using var ms = new MemoryStream();
        ser.Serialize(ms, input);
        ms.Position = 0;
        return ser.Deserialize<T>(ms);
    }
}
