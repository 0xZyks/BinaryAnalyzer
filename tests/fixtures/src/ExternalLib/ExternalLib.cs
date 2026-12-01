using System;
using System.Runtime.CompilerServices;

// ExportedType (type forwarders) dans la table ExportedType
[assembly: TypeForwardedTo(typeof(System.Text.StringBuilder))]
[assembly: TypeForwardedTo(typeof(System.Collections.Generic.Dictionary<,>))]

namespace ExternalLib
{
    /// TypeRef cross-assembly (ResolutionScope = AssemblyRef ExternalLib)
    public abstract class ExternalBase
    {
        protected int _baseValue;
        public virtual string Describe() => $"ExternalBase({_baseValue})";
        public abstract int Compute(int x);
    }

    public interface IExternalService
    {
        void Execute();
        int Priority { get; }
    }

    public class ExternalGeneric<T> where T : notnull
    {
        public T Value { get; set; } = default!;
        public class Nested<U>   // TypeRef imbriqué générique cross-assembly
        {
            public U? Inner;
        }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public sealed class ExternalMarkerAttribute : Attribute
    {
        public ExternalMarkerAttribute(string tag) { Tag = tag; }
        public string Tag { get; }
        public int Level { get; set; }
    }

    public enum ExternalColor : byte { Red = 1, Green = 2, Blue = 4 }

    public struct ExternalPoint
    {
        public int X, Y;
        public ExternalPoint(int x, int y) { X = x; Y = y; }
    }
}
