# KASerializer

A reflection-free binary serializer that compiles a per-type IL-emit
serializer/deserializer on first use and caches it. Ported from HCore V2's
`Kernel.AFCP.Serializer` (itself a port of an earlier implementation) and split
out as a standalone, dependency-free library.

Shared by both [AFCP](https://github.com/Ardumine/afcp) (the byte-stream
protocol) and the HCore AFCP connector module — neither of which this library
references or knows about.

## Design

- **Reflection-free on the hot path.** Per-type `(de)serialize` methods are
  emitted with `System.Reflection.Emit.DynamicMethod` and compiled into
  delegates via expression trees (`FastMethodInfo`) on first use, then cached
  in a `ConcurrentDictionary<Type, KATransformerForType>`. Serialization never
  calls `MethodInfo.Invoke` per object.
- **Little-endian** wire format. Not self-describing — both ends must agree on
  the type `T` at the call site (the derived/polymorphic path is the exception:
  it writes the assembly-qualified type name).
- **Stream-based.** `Serialize<T>(Stream, T?)` / `Deserialize<T>(Stream)`.

## Supported types

| Category | Detail |
|---|---|
| Unmanaged primitives & structs | `int`, `long`, `short`, `byte`, `float`, `double`, `bool`, enums, unmanaged structs — memcpy'd |
| `string` | UTF-16, length-prefixed; null + empty supported |
| `Guid` | 16 raw bytes |
| Classes | public get/set properties; `[IgnoreParse]` to skip a property |
| Nullable reference types | null-flag byte prefix |
| 1D arrays | unmanaged (bulk memcpy) and managed (per-element) |
| `List<T>` | unmanaged (`CollectionsMarshal.AsSpan` + `MemoryMarshal.AsBytes`) and managed |
| `Dictionary<TKey, TValue>` | via the internal `_entries`/`_count` fields |
| Polymorphic classes | writes the assembly-qualified runtime type name; `Serialize<BaseType>` round-trips a derived instance |

## Usage

```csharp
using KASerializer;

var ser = new Serializer();
using var ms = new MemoryStream();
ser.Serialize(ms, new Person { Name = "Ada", Age = 36 });
ms.Position = 0;
var back = ser.Deserialize<Person>(ms);
```

## Limitations

- **`Nullable<T>` *value* types are NOT supported** (e.g. `int?`). The
  `NullableSerializer` uses `Ldnull`+`Ceq`, which is reference-type-only. Use
  the `long X` + `bool HasX` flag-pair idiom if a nullable value must cross the
  wire.
- **Class deserialization requires a public parameterless constructor.** A
  positional `record` needs an explicit `public T() : this(...)`. The
  `ClassSerializer` constructs then sets properties.
- **`List<T>`/`Dictionary<,>` reach into private fields** (`_items`/`_size`,
  `_entries`/`_count`) via reflection at emit time. This is fragile across .NET
  versions — it throws a clear error if the fields are absent. Verified on
  net10.0.
- **Abstract base classes cannot be the declared type for the polymorphic
  path.** The derived transformer builds a class transformer for the declared
  type first (as the fallback for the runtime-type-equals-declared-type case),
  and an abstract class has no public parameterless constructor. Use a concrete
  non-sealed base class for polymorphism.
- **`Span<T>` cannot be serialized** — use an array. (The serializer throws
  early if it detects a span type.)
- **No circular references.** Object graphs are serialized as trees; a cycle
  will overflow the stack.

## Layout

```
src/KASerializer/             the library
  Serializer.cs               the engine (type classification + caching + public API)
  KAType.cs                   type classification (KASubTypes enum)
  FastMethod.cs               compiled delegate wrapper for MethodInfo
  SerializerTools.cs          reflection helpers classifying Type -> KASubTypes
  Attributes.cs               [IgnoreParse]
  Serializers/                per-category IL emitters
    UnmanagedSerializer.cs    unmanaged structs/enums (memcpy)
    StringSerializer.cs       UTF-16 length-prefixed (null + empty safe)
    GuidSerializer.cs         16-byte
    ClassSerializer.cs        classes (property-based)
    NullableSerializer.cs     null-flag wrapper for reference types
    ArraySerializer.cs        1D arrays (unmanaged + managed)
    ListaSerializer.cs        List<T> (unmanaged + managed)
    DictSerializer.cs         Dictionary<TKey,TValue>
    DerivedSerializer.cs      polymorphic (writes assembly-qualified type name)
    SpanSerializer.cs         (present but Span<T> is rejected at classify time)
test/KASerializer.Tests/      xUnit test suite (64 tests)
  Samples.cs                  annotated usage examples
  Types.cs                    shared test type definitions
  TestBase.cs                 RoundTrip<T> helper
  PrimitiveTests.cs           min/max, NaN/Infinity, flags enums
  StringGuidTests.cs          edge cases (null, empty, unicode, null chars)
  CollectionTests.cs          arrays, lists, dictionaries — empty, null entries
  ClassStructTests.cs         deep nesting, polymorphism, IgnoreParse
  NullableTests.cs            reference-type nullables
  ConcurrencyTests.cs         10 threads × 100 round-trips + mixed types
  StressTests.cs              1M array, 100k loop, 1MB string, deep nesting
```

## Build & test

```bash
dotnet build
dotnet test
```
