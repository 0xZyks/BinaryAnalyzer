using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Kitchensink.Structs
{
    // ---- Struct basique avec méthodes, ctor, interface ----
    public struct Point : IEquatable<Point>
    {
        public int X;
        public int Y;
        public static readonly Point Origin = new(0, 0);
        public Point(int x, int y) { X = x; Y = y; }
        public Point() : this(-1, -1) { }                     // ctor sans param explicite (C# 10)
        public readonly double Length => Math.Sqrt(X * X + Y * Y);   // readonly member
        public bool Equals(Point o) => X == o.X && Y == o.Y;
        public override bool Equals(object? obj) => obj is Point p && Equals(p);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
        public void Deconstruct(out int x, out int y) { x = X; y = Y; }
    }

    public readonly struct ImmutableVector
    {
        public readonly double X, Y, Z;
        public ImmutableVector(double x, double y, double z) { X = x; Y = y; Z = z; }
    }

    // ref struct (IsByRefLikeAttribute) + champ ref (C# 11)
    public ref struct SpanWrapper
    {
        public Span<int> Data;
        public ref int First;
        public SpanWrapper(Span<int> d) { Data = d; First = ref d[0]; }
    }

    public readonly ref struct ReadOnlyRefStruct { public readonly ReadOnlySpan<char> Text; }

    public record struct RecordStruct(int A, string B);
    public readonly record struct ReadonlyRecordStruct(double Value);

    // ---- Layouts : ClassLayout / FieldLayout ----
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PackedStruct { public byte A; public int B; public short C; }

    [StructLayout(LayoutKind.Sequential, Pack = 4, Size = 64)]
    public struct SizedStruct { public long A; }

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public struct Union                                    // FieldOffset -> table FieldLayout
    {
        [FieldOffset(0)] public long AsLong;
        [FieldOffset(0)] public double AsDouble;
        [FieldOffset(0)] public int Low;
        [FieldOffset(4)] public int High;
        [FieldOffset(8)] public byte Tail;
    }

    [StructLayout(LayoutKind.Auto)]
    public struct AutoLayout { public int A; public string B; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct NativeInterop
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;   // FieldMarshal
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public int[] Values;
        [MarshalAs(UnmanagedType.Bool)] public bool Flag;
        [MarshalAs(UnmanagedType.LPStr)] public string Ansi;
    }

    // ---- Fixed size buffers (unsafe, FixedBufferAttribute + nested type <X>e__FixedBuffer) ----
    public unsafe struct FixedBuffers
    {
        public fixed byte Bytes[16];
        public fixed char Chars[8];
        public fixed double Doubles[2];
        public int Length;
    }

    // Inline arrays (C# 12, InlineArrayAttribute)
    [InlineArray(8)]
    public struct Buffer8 { private int _element0; }

    // Struct générique imbriquée + struct vide
    public struct Empty { }
    public struct Outer { public struct Inner { public struct Deepest { public int V; } } }

    public static class StructOps
    {
        public static int Use()
        {
            var p = new Point(3, 4);
            var (x, y) = p;                         // deconstruction
            Point q = default;                      // initobj
            object boxed = p;                       // box
            var unboxed = (Point)boxed;             // unbox.any
            var u = new Union { AsLong = 0x0000000100000002 };
            var buf = new Buffer8();
            buf[0] = 1; buf[7] = 8;
            var rs = new RecordStruct(1, "a") with { A = 2 };
            Span<int> s = stackalloc int[4];
            var w = new SpanWrapper(s);
            w.First = 99;
            return x + y + q.X + unboxed.Y + u.Low + u.High + buf[7] + rs.A + s[0];
        }
    }
}
