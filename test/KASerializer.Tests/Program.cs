using KASerializer;

// Comprehensive round-trip tests for the KASerializer engine.
// Each case serializes to a MemoryStream, deserializes, and asserts equality.

var failures = new List<string>();
var passed = 0;

void Check<T>(string name, T? input, Func<T?, T?, bool> eq)
{
    try
    {
        var ser = new Serializer();
        using var ms = new MemoryStream();
        ser.Serialize(ms, input);
        ms.Position = 0;
        var back = ser.Deserialize<T>(ms);
        if (eq(input, back))
        {
            passed++;
        }
        else
        {
            failures.Add($"[FAIL] {name}: expected={input} got={back}");
        }
    }
    catch (Exception ex)
    {
        failures.Add($"[EX ] {name}: {ex.GetType().Name}: {ex.Message}");
    }
}

// --- Primitives / unmanaged ---
Check("int", 42, (a, b) => a!.Equals(b));
Check("long", 0x123456789ABCDEF, (a, b) => a!.Equals(b));
Check("double", 3.14159265358979, (a, b) => a!.Equals(b));
Check("float", 2.71828f, (a, b) => a!.Equals(b));
Check("bool", true, (a, b) => a!.Equals(b));
Check("byte", (byte)255, (a, b) => a!.Equals(b));
Check("short", (short)-1234, (a, b) => a!.Equals(b));
Check("enum", Day.Wednesday, (a, b) => a!.Equals(b));

// --- Unmanaged struct ---
Check("vec", new Vec(1.5f, -2.5f, 7), (a, b) => a.Equals(b));

// --- Strings ---
Check("string", "hello world", (a, b) => a == b);
Check("string-empty", "", (a, b) => a == b);
Check("string-null", (string?)null, (a, b) => a == b);
Check("string-unicode", "héllo wörld 日本語", (a, b) => a == b);

// --- Guid ---
var g = Guid.NewGuid();
Check("guid", g, (a, b) => a!.Equals(b));

// --- Arrays ---
Check("int[]", new[] { 1, 2, 3, 4, 5 }, (a, b) => a!.SequenceEqual(b!));
Check("int[]-empty", Array.Empty<int>(), (a, b) => a!.Length == 0 && b!.Length == 0);
Check("string[]", new[] { "a", "bb", "ccc" }, (a, b) => a!.SequenceEqual(b!));
Check("byte[]", new byte[] { 0, 1, 2, 255, 128 }, (a, b) => a!.SequenceEqual(b!));

// --- Lists ---
Check("List<int>", new List<int> { 10, 20, 30 }, (a, b) => a!.SequenceEqual(b!));
Check("List<int>-empty", new List<int>(), (a, b) => a!.Count == 0 && b!.Count == 0);
Check("List<string>", new List<string?> { "x", "yy", null, "zzz" }, (a, b) => a!.SequenceEqual(b!));

// --- Dictionary ---
Check("Dict<string,int>",
    new Dictionary<string, int> { ["one"] = 1, ["two"] = 2, ["three"] = 3 },
    (a, b) => a!.Count == b!.Count && a.All(kv => b!.ContainsKey(kv.Key) && b[kv.Key] == kv.Value));

// --- Class ---
Check("person", new Person { Name = "Ada", Age = 36, Id = Guid.NewGuid() },
    (a, b) => a!.Name == b!.Name && a.Age == b!.Age && a.Id == b!.Id);

// --- Class with [IgnoreParse] (skipped property) ---
Check("holder", new Holder { Keep = "kept", SkipMe = "should-not-cross" },
    (a, b) => a!.Keep == b!.Keep && b!.SkipMe == "default");

// --- Nullable reference class ---
Check("person-null", (Person?)null, (a, b) => a == b);

// --- Derived / polymorphic (writes assembly-qualified type name) ---
// The polymorphic path is entered via the GENERIC API with a BASE type:
// Serialize<Animal> wraps in the derived transformer, which writes the runtime
// type name then recurses via the non-generic Serialize(stream, obj, type).
var ser2 = new Serializer();
using (var ms = new MemoryStream())
{
    ser2.Serialize(ms, (Animal)new Dog { Name = "Rex", Breed = "Lab" });
    ms.Position = 0;
    var back = ser2.Deserialize<Animal>(ms);
    if (back is Dog d && d.Name == "Rex" && d.Breed == "Lab") passed++;
    else failures.Add($"[FAIL] derived: got {back} (type {back?.GetType().Name})");
}

// --- Nested class (recursive) ---
Check("nested", new Outer { Id = 7, Inner = new Inner { Value = 99 } },
    (a, b) => a!.Id == b!.Id && a.Inner!.Value == b.Inner!.Value);
Check("nested-null-inner", new Outer { Id = 7, Inner = null },
    (a, b) => a!.Id == b!.Id && a.Inner == null && b!.Inner == null);

// --- Positional record (needs explicit parameterless ctor — documented gotcha) ---
Check("point", new Point(3, 4), (a, b) => a!.X == b!.X && a.Y == b!.Y);

// --- Large array (stress the unmanaged fast path) ---
var big = Enumerable.Range(0, 100_000).Select(i => (float)i).ToArray();
Check("float[100k]", big, (a, b) => a!.SequenceEqual(b!));

// --- Report ---
Console.WriteLine($"passed: {passed}");
Console.WriteLine($"failed: {failures.Count}");
foreach (var f in failures) Console.WriteLine(f);
if (failures.Count > 0) Environment.Exit(1);
Console.WriteLine("ALL OK");

// ---- Types ----

enum Day { Monday, Tuesday, Wednesday, Thursday, Friday }

struct Vec(float x, float y, int z)
{
    public float X = x;
    public float Y = y;
    public int Z = z;
}

class Person
{
    public string? Name { get; set; }
    public int Age { get; set; }
    public Guid Id { get; set; }
}

class Holder
{
    public string? Keep { get; set; }
    [IgnoreParse] public string? SkipMe { get; set; } = "default";
}

class Animal { public string? Name { get; set; } }
class Dog : Animal { public string? Breed { get; set; } }

class Outer
{
    public int Id { get; set; }
    public Inner? Inner { get; set; }
}
class Inner { public int Value { get; set; } }

record Point(int X, int Y)
{
    public Point() : this(0, 0) { }
}
