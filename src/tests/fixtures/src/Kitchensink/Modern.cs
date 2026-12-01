using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Kitchensink.Basics;
using Kitchensink.Inheritance;
using Kitchensink.Structs;

namespace Kitchensink.Modern
{
    // ---- Records (EqualityContract, <Clone>$, PrintMembers, Deconstruct, init accessors modreq(IsExternalInit)) ----
    public record Animal(string Name, int Legs);
    public record Bird(string Name, bool CanFly) : Animal(Name, 2);
    public sealed record Empty;
    public abstract record AbstractRecord { public required string Id { get; init; } }   // required -> RequiredMemberAttribute

    // Primary constructor sur classe (C# 12)
    public class Service(string endpoint, int retries = 3)
    {
        public string Endpoint => endpoint;
        public int Retries { get; } = retries;
    }

    // file-local type (nom mangled <Modern>F...__Hidden)
    file class Hidden { public int X; }

    // ---- Nested types à plusieurs niveaux + visibilités (table NestedClass) ----
    public class Container
    {
        public class PublicNested { public class Deep { public class Deeper { } } }
        private class PrivateNested { }
        protected class ProtectedNested { }
        internal class InternalNested { }
        protected internal class ProtIntNested { }
        private protected class PrivProtNested { }
        public interface INested { }
        public enum NestedEnum { A, B }
        public delegate void NestedDelegate();
        public struct NestedStruct { }
        public record NestedRecord(int X);
        public static int UsePrivate() => new PrivateNested().GetHashCode();
    }

    // ---- Flow de contrôle : switch (table de sauts), string switch (hash), patterns, goto ----
    public static class ControlFlow
    {
        public static string DenseSwitch(int x) => x switch           // opcode switch
        {
            0 => "zero", 1 => "one", 2 => "two", 3 => "three", 4 => "four", 5 => "five",
            _ => "many",
        };

        public static int StringSwitch(string s)                       // ComputeStringHash
        {
            switch (s)
            {
                case "alpha": return 1; case "beta": return 2; case "gamma": return 3;
                case "delta": return 4; case "epsilon": return 5; case "zeta": return 6;
                case "eta": return 7; case "theta": return 8;
                default: return 0;
            }
        }

        public static string Patterns(object? o) => o switch
        {
            null => "null",
            int i when i < 0 => "negative int",
            int and (0 or 1) => "bit",
            int i => $"int {i}",
            string { Length: 0 } => "empty string",
            string s => "string " + s,
            Point { X: 0, Y: var y } => $"on Y axis at {y}",
            Circle { Radius: > 10 } c => "big circle",
            int[] { Length: >= 2 } arr and [1, _, ..] => "list pattern",
            (int a, int b) => $"tuple {a},{b}",
            IEnumerable<int> e => "seq",
            not IDisposable => "not disposable",
            _ => "other",
        };

        public static int Goto(int n)
        {
            int i = 0;
        loop:
            if (i >= n) goto done;
            i++;
            goto loop;
        done:
            return i;
        }

        public static int Loops(int[] xs)
        {
            int r = 0;
            for (int i = 0; i < xs.Length; i++) { if (xs[i] < 0) continue; r += xs[i]; }
            foreach (var x in xs) r ^= x;
            int j = 0; while (j < 3) j++;
            do { j--; } while (j > 0);
            return r;
        }

        public static long Arithmetic(int a, long b, float f, double d, uint u, ulong ul, short s, byte by)
        {
            long r = a + b - (long)f * (long)d / (u == 0 ? 1 : u);
            r %= 7; r <<= 2; r >>= 1; r >>>= 1; r &= 0xFF; r |= 0x100; r ^= 0x0F; r = ~r; r = -r;
            ul = ul >> 3;                    // shr.un
            int cmp = a < b ? 1 : a > b ? 2 : a <= s ? 3 : a >= by ? 4 : 0;
            bool both = a > 0 && b > 0 || !(f > 0);
            float nan = float.NaN; double inf = double.PositiveInfinity;
            decimal dec = 1.1m * a;          // decimal ops = appels de méthodes
            return r + cmp + (both ? 1 : 0) + (long)ul + (long)dec;
        }
    }

    // ---- Tuples, nullable, interpolation, dynamic, collections ----
    public static class Misc
    {
        public static (int Sum, int Count) Stats(IEnumerable<int> xs) => (xs.Sum(), xs.Count()); // TupleElementNamesAttribute
        public static (int, int, int, int, int, int, int, int, int, string Last) BigTuple() => (1, 2, 3, 4, 5, 6, 7, 8, 9, "ten"); // ValueTuple`8 + TRest

        public static int? NullableInt(int? x) => x.HasValue ? x * 2 : null;
        public static string? NullableRef(string? s) => s?.ToUpper() ?? "default";

        public static string Interp(int a, double b) => $"a={a,5} b={b:F3} {{braces}} {DateTime.Now:yyyy}"; // DefaultInterpolatedStringHandler

        public static object Dynamic(dynamic d) => d.Foo(1) + d.Bar;    // CallSite<>, Microsoft.CSharp binder

        public static List<int> CollectionExpr() => [1, 2, 3, .. Enumerable.Range(4, 3)]; // C# 12

        public static string Strings()
        {
            string verbatim = @"C:\path\with ""quotes""";
            string raw = """
                Raw string literal with "quotes" and {braces}
                """;
            string utf = "Ünïcødé — 中文 — العربية — 🎉 — \0 nul inside — \uFFFF";
            ReadOnlySpan<byte> u8 = "utf8 literal"u8;                     // RVA data
            var sb = new StringBuilder();                                  // TypeRef forwardé
            sb.Append(verbatim).Append(raw).Append(utf).Append(u8.Length);
            return sb.ToString();
        }

        public static string Empty() => "";
        public static string Long() => new string('x', 0) + "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"; // blob > 127 octets (compressed length 2 bytes)

        public static Type[] Typeofs() => new[]
        {
            typeof(int), typeof(int[]), typeof(int[,]), typeof(int*), typeof(List<>), typeof(Dictionary<,>),
            typeof(List<int>), typeof(Container.PublicNested.Deep), typeof(void), typeof(TypedReference),
            typeof(Hidden),
        };

        public static RuntimeMethodHandle Ldtoken() => ((Func<int>)(() => 0)).Method.MethodHandle;
    }
}
