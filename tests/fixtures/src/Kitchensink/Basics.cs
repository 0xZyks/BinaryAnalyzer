using System;
using System.Collections.Generic;

// Type sans namespace (Namespace vide dans TypeDef)
public class GlobalNamespaceType
{
    public static int Answer = 42;
}

namespace Kitchensink.Basics
{
    // ---- Enums : tous les types sous-jacents + Flags ----
    public enum Color { Red, Green, Blue }
    public enum SByteEnum : sbyte { Min = sbyte.MinValue, Zero = 0, Max = sbyte.MaxValue }
    public enum ByteEnum : byte { A = 1, B = 255 }
    public enum ShortEnum : short { Neg = -1, Pos = 1000 }
    public enum UShortEnum : ushort { Big = 65535 }
    public enum UIntEnum : uint { Huge = 0xFFFFFFFF }
    public enum LongEnum : long { Min = long.MinValue, Max = long.MaxValue }
    public enum ULongEnum : ulong { Max = ulong.MaxValue }

    [Flags]
    public enum Permissions
    {
        None = 0,
        Read = 1 << 0,
        Write = 1 << 1,
        Execute = 1 << 2,
        All = Read | Write | Execute,
    }

    // ---- Constantes (table Constant) de tous les types élémentaires ----
    public static class Constants
    {
        public const bool Bool = true;
        public const char Char = 'Z';
        public const sbyte I1 = -8;
        public const byte U1 = 200;
        public const short I2 = -1234;
        public const ushort U2 = 60000;
        public const int I4 = int.MinValue;
        public const uint U4 = uint.MaxValue;
        public const long I8 = long.MinValue;
        public const ulong U8 = ulong.MaxValue;
        public const float R4 = 3.14159f;
        public const double R8 = Math.E;
        public const string Str = "constant string with unicode: ✓ λ 🚀";
        public const string? NullStr = null;
        public const object? NullObj = null;
        public const Color EnumConst = Color.Blue;
        public const decimal Dec = 79228162514264337593543950335m; // -> DecimalConstantAttribute, pas Constant
        public static readonly DateTime ReadonlyDate = new DateTime(2000, 1, 1);
    }

    // ---- Classe "classique" : champs, ctors, cctor, propriétés, méthodes, overloads ----
    public class Person : IComparable<Person>, IEquatable<Person>
    {
        public static int InstanceCount;                       // static field
        private static readonly string s_species;              // initialisé par .cctor
        private readonly Guid _id = Guid.NewGuid();             // initialiseur de champ dans ctor
        protected internal string _name;                        // FamORAssem
        private protected int _age;                             // FamANDAssem
        internal DateTime _birth;                               // Assembly
        public volatile bool IsDirty;                           // modreq(IsVolatile)

        static Person() { s_species = "Homo sapiens"; }

        public Person() : this("anonymous", 0) { }
        public Person(string name, int age) { _name = name; _age = age; InstanceCount++; }

        // Auto-propriété, propriété avec backing field, get-only, init-only, static
        public string Name { get => _name; set => _name = value ?? throw new ArgumentNullException(nameof(value)); }
        public int Age { get => _age; private set => _age = value; }
        public string Nickname { get; set; } = "";
        public Guid Id => _id;
        public string Email { get; init; } = "";
        public static string Species => s_species;

        // Indexer (propriété avec paramètres + DefaultMemberAttribute)
        private readonly Dictionary<string, string> _tags = new();
        public string this[string key]
        {
            get => _tags.TryGetValue(key, out var v) ? v : "";
            set => _tags[key] = value;
        }

        // Overloads
        public void Greet() => Console.WriteLine($"Hi, I'm {_name}");
        public void Greet(string other) => Console.WriteLine($"Hi {other}, I'm {_name}");
        public void Greet(Person other, bool formal = false) => Greet(formal ? "M. " + other.Name : other.Name);

        public int CompareTo(Person? other) => other is null ? 1 : _age.CompareTo(other._age);
        public bool Equals(Person? other) => other is not null && _id == other._id;
        public override bool Equals(object? obj) => obj is Person p && Equals(p);
        public override int GetHashCode() => _id.GetHashCode();
        public override string ToString() => $"{_name} ({_age})";

        // Opérateurs (op_Equality, op_Implicit, ...)
        public static bool operator ==(Person? a, Person? b) => a is null ? b is null : a.Equals(b);
        public static bool operator !=(Person? a, Person? b) => !(a == b);
        public static Person operator +(Person p, int years) => new(p._name, p._age + years);
        public static implicit operator string(Person p) => p._name;
        public static explicit operator int(Person p) => p._age;
        public static bool operator true(Person p) => p._age > 0;
        public static bool operator false(Person p) => p._age <= 0;

        // Finalizer (Finalize override)
        ~Person() { }
    }

    // ---- Classes statiques, sealed, abstract, partial ----
    public static class MathUtils
    {
        public static int Add(int a, int b) => a + b;
        public static long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1); // récursion
        public static int Checked(int a, int b) => checked(a * b);               // mul.ovf
        public static uint Unchecked(uint a) => unchecked(a + 0xFFFFFFFF);
        public static double Mixed(float f, double d, decimal m) => f + d + (double)m;
    }

    public sealed class SealedThing { public int Value; }

    public partial class PartialClass { public int FromPartA() => 1; }
    public partial class PartialClass { public int FromPartB() => 2; }

    // ---- Paramètres : ref / out / in / params / optionnels / nommés / ref readonly ----
    public static class Parameters
    {
        public static void Ref(ref int x) => x++;
        public static void Out(out int x, out string s) { x = 1; s = "out"; }
        public static int In(in Basics.LargeStruct s) => s.A + s.B;
        public static int Params(params int[] values) { int t = 0; foreach (var v in values) t += v; return t; }
        public static int ParamsObj(string fmt, params object?[] args) => args.Length;
        public static string Optional(int a = 10, string b = "default", Color c = Color.Green,
                                      double d = 1.5, object? o = null, char ch = '\n',
                                      bool flag = false, long big = -1L, DateTime dt = default) => $"{a}{b}{c}{d}{ch}{flag}{big}";
        public static ref int RefReturn(int[] arr, int idx) => ref arr[idx];
        public static ref readonly int RefReadonlyReturn(int[] arr) => ref arr[0];
        public static void RefReadonlyParam(ref readonly int x) { }
        public static void Scoped(scoped Span<int> s) { }
    }

    public struct LargeStruct { public int A, B, C, D; public long E, F; }

    // ---- Tableaux : SZArray, jagged, multi-dim (ARRAY sig), tableaux de structs ----
    public static class Arrays
    {
        public static int[] Single = { 1, 2, 3, 4, 5, 6, 7, 8 };                  // FieldRVA + InitializeArray
        public static byte[] Bytes = { 0xDE, 0xAD, 0xBE, 0xEF, 0xCA, 0xFE, 0xBA, 0xBE, 1, 2, 3, 4 };
        public static int[][] Jagged = { new[] { 1 }, new[] { 2, 3 } };
        public static int[,] Matrix = { { 1, 2 }, { 3, 4 } };
        public static string[,,] Cube = new string[2, 3, 4];
        public static ReadOnlySpan<byte> SpanData => new byte[] { 10, 20, 30, 40 };  // RVA direct
        public static long[] Longs = { long.MaxValue, long.MinValue, 0, 1 };

        public static int SumMatrix(int[,] m)
        {
            int s = 0;
            for (int i = 0; i < m.GetLength(0); i++)
                for (int j = 0; j < m.GetLength(1); j++)
                    s += m[i, j];
            return s;
        }

        public static int[] Slice(int[] a) => a[1..^1];   // Range / Index
    }
}
