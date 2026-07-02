using KASerializer;

namespace KASerializer.Tests;

// Usage examples for KASerializer — not tests, just sample code to read.
// Build:  dotnet build
// Run tests:  dotnet test

public static class SampleUsage
{
    // --- Basic primitive round-trip ---
    public static void Example_Primitive()
    {
        var ser = new Serializer();
        using var ms = new MemoryStream();

        ser.Serialize(ms, 42);
        ms.Position = 0;
        int val = ser.Deserialize<int>(ms);
        // val == 42
    }

    // --- String round-trip ---
    public static void Example_String()
    {
        var ser = new Serializer();
        using var ms = new MemoryStream();

        ser.Serialize(ms, "hello world");
        ms.Position = 0;
        string s = ser.Deserialize<string>(ms);
        // s == "hello world"
    }

    // --- Class with properties ---
    public static void Example_Class()
    {
        var ser = new Serializer();
        var person = new Person { Name = "Alice", Age = 30, Id = Guid.NewGuid() };

        using var ms = new MemoryStream();
        ser.Serialize(ms, person);
        ms.Position = 0;
        var back = ser.Deserialize<Person>(ms);
        // back.Name == "Alice", back.Age == 30, back.Id == person.Id
    }

    // --- Array of unmanaged values ---
    public static void Example_Array()
    {
        var ser = new Serializer();
        int[] nums = [1, 2, 3, 4, 5];

        using var ms = new MemoryStream();
        ser.Serialize(ms, nums);
        ms.Position = 0;
        int[] back = ser.Deserialize<int[]>(ms);
        // back == [1, 2, 3, 4, 5]
    }

    // --- List<T> ---
    public static void Example_List()
    {
        var ser = new Serializer();
        var list = new List<string> { "a", "b", "c" };

        using var ms = new MemoryStream();
        ser.Serialize(ms, list);
        ms.Position = 0;
        var back = ser.Deserialize<List<string>>(ms);
        // back == ["a", "b", "c"]
    }

    // --- Dictionary ---
    public static void Example_Dictionary()
    {
        var ser = new Serializer();
        var dict = new Dictionary<string, int> { ["one"] = 1, ["two"] = 2 };

        using var ms = new MemoryStream();
        ser.Serialize(ms, dict);
        ms.Position = 0;
        var back = ser.Deserialize<Dictionary<string, int>>(ms);
        // back["one"] == 1, back["two"] == 2
    }

    // --- Polymorphic types (derived classes) ---
    public static void Example_Polymorphic()
    {
        var ser = new Serializer();
        using var ms = new MemoryStream();

        // Serialize a derived type through a base-class reference.
        ser.Serialize(ms, (Animal)new Dog { Name = "Rex", Breed = "Lab" });
        ms.Position = 0;
        var back = ser.Deserialize<Animal>(ms);
        // back is Dog with Name="Rex" and Breed="Lab"
    }

    // --- Nullable reference types ---
    public static void Example_Nullable()
    {
        var ser = new Serializer();
        using var ms = new MemoryStream();

        ser.Serialize(ms, (Person?)null);
        ms.Position = 0;
        var back = ser.Deserialize<Person?>(ms);
        // back is null
    }

    // --- [IgnoreParse] to skip properties ---
    public static void Example_IgnoreParse()
    {
        var ser = new Serializer();
        var h = new Holder { Keep = "persisted", SkipMe = "ephemeral" };

        using var ms = new MemoryStream();
        ser.Serialize(ms, h);
        ms.Position = 0;
        var back = ser.Deserialize<Holder>(ms);
        // back.Keep == "persisted", back.SkipMe == "default" (not serialized)
    }
}
