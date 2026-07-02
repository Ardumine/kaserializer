using KASerializer;

namespace KASerializer.Tests;

enum Day { Monday, Tuesday, Wednesday, Thursday, Friday }

enum ByteEnum : byte { Alpha, Beta, Gamma = 100 }

[Flags]
enum FlagsEnum { None = 0, Read = 1, Write = 2, Execute = 4 }

struct Vec(float x, float y, int z)
{
    public float X = x;
    public float Y = y;
    public int Z = z;
}

struct ManagedVec
{
    public ManagedVec() { }
    public int Id { get; set; }
    public string? Label { get; set; }
}

class Person
{
    public string? Name { get; set; }
    public int Age { get; set; }
    public Guid Id { get; set; }
}

class BigClass
{
    public int P0 { get; set; }
    public int P1 { get; set; }
    public int P2 { get; set; }
    public int P3 { get; set; }
    public int P4 { get; set; }
    public int P5 { get; set; }
    public int P6 { get; set; }
    public int P7 { get; set; }
    public int P8 { get; set; }
    public int P9 { get; set; }
    public int P10 { get; set; }
    public int P11 { get; set; }
    public int P12 { get; set; }
    public int P13 { get; set; }
    public int P14 { get; set; }
    public int P15 { get; set; }
    public int P16 { get; set; }
    public int P17 { get; set; }
    public int P18 { get; set; }
    public int P19 { get; set; }
}

class Holder
{
    public string? Keep { get; set; }
    [IgnoreParse] public string? SkipMe { get; set; } = "default";
}

class MultiIgnore
{
    public string? Save { get; set; }
    [IgnoreParse] public string? Temp1 { get; set; } = "temp1";
    [IgnoreParse] public string? Temp2 { get; set; } = "temp2";
}

class Animal { public string? Name { get; set; } }

class Dog : Animal { public string? Breed { get; set; } }

class Cat : Animal { public bool Indoor { get; set; } }

class Outer
{
    public int Id { get; set; }
    public Inner? Inner { get; set; }
}

class Inner { public int Value { get; set; } }

class Level1
{
    public string? Name { get; set; }
    public Level2? Next { get; set; }
}

class Level2
{
    public int Id { get; set; }
    public Level3? Next { get; set; }
}

class Level3
{
    public Guid Key { get; set; }
    public Level4? Next { get; set; }
}

class Level4
{
    public double Value { get; set; }
    public Level5? Next { get; set; }
}

class Level5
{
    public bool Flag { get; set; }
    public int[]? Data { get; set; }
}

record Point(int X, int Y)
{
    public Point() : this(0, 0) { }
}
