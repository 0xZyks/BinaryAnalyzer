using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Kitchensink.Basics;

namespace Kitchensink.Attributes
{
    [AttributeUsage(AttributeTargets.Module)]
    public sealed class ModuleTagAttribute : Attribute { public ModuleTagAttribute(string s) { } }

    // Attribut qui couvre TOUS les types d'arguments possibles dans un blob CustomAttribute
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    public sealed class EverythingAttribute : Attribute
    {
        public EverythingAttribute() { }
        public EverythingAttribute(bool b, char c, sbyte i1, byte u1, short i2, ushort u2, int i4, uint u4,
                                   long i8, ulong u8, float r4, double r8, string? s, Type? t, Color e, object? boxed) { }
        public EverythingAttribute(int[] ints, string?[] strs, Type[] types, object[] objs, Color[] enums) { }
        public EverythingAttribute(params object[] all) { }

        // Named args : FIELD et PROPERTY
        public string? NamedField;
        public Type? TypeField;
        public object? ObjectField;
        public int[]? ArrayProp { get; set; }
        public Permissions FlagsProp { get; set; }
        public ExternalLib.ExternalColor ExternalEnumProp { get; set; }   // enum d'une autre assembly
    }

    [AttributeUsage(AttributeTargets.GenericParameter | AttributeTargets.ReturnValue | AttributeTargets.Parameter)]
    public sealed class TargetAttribute : Attribute { }

    public class GenericAttribute<T> : Attribute { public T? Value { get; set; } }   // C# 11 attribut générique

    [Everything(true, 'c', -1, 255, -300, 60000, -70000, 4000000000, long.MinValue, ulong.MaxValue,
                1.5f, -2.25, "str", typeof(System.Collections.Generic.List<int>), Color.Blue, 123)]
    [Everything(true, 'c', 0, 0, 0, 0, 0, 0, 0, 0, 0f, 0d, null, null, Color.Red, null)]
    [Everything(new[] { 1, 2, 3 }, new[] { "a", null }, new[] { typeof(int), typeof(string[]), typeof(int*) },
                new object[] { 1, "two", typeof(void), Color.Green, new[] { 1L } }, new[] { Color.Red, Color.Blue })]
    [Everything(1, "x", 2.0, 'c', typeof(Type), null)]
    [Everything(NamedField = "named", TypeField = typeof(System.Collections.Generic.Dictionary<,>),
                ObjectField = Permissions.All, ArrayProp = new[] { 9, 8 }, FlagsProp = Permissions.Read | Permissions.Write,
                ExternalEnumProp = ExternalLib.ExternalColor.Blue)]
    [Everything(TypeField = typeof(Outer.Nested.Deeper))]           // nom de type imbriqué "Outer+Nested+Deeper"
    [Everything(TypeField = typeof(GenericAttribute<>))]
    [GenericAttribute<string>(Value = "generic")]
    [ExternalLib.ExternalMarker("on-type", Level = 1)]
    [ExternalLib.ExternalMarker("twice")]
    [Serializable]                                                   // pseudo-attribute -> flag TypeAttributes.Serializable
    [DebuggerDisplay("{ToString()}")]
    [Description("A fully attributed class")]
    public class Decorated<[Target] T>                               // CA sur GenericParam
    {
        [Everything(NamedField = "field")] [NonSerialized] public int Field;   // NonSerialized = pseudo
        [Obsolete("use something else", error: false)] public void Old() { }
        [Obsolete("hard", true)] public void VeryOld() { }

        [return: Target]
        [Everything]
        public string Method([Target] int p, [CallerMemberName] string caller = "",
                             [CallerLineNumber] int line = 0, [NotNull] object? x = null) => caller;

        [Everything] public event EventHandler? Ev;
        [Everything] public int Prop { [Everything] get; [Everything] set; }

        [Conditional("DEBUG")] public static void DebugOnly() { }
        [EditorBrowsable(EditorBrowsableState.Never)] public void Hidden() { }
        [DoesNotReturn] public static void Fail() => throw new Exception();
        [SpecialName] public void Special() { }
    }

    public class Outer
    {
        public static int Initialized;
        [ModuleInitializer] internal static void Init() { Initialized = 1; }   // module initializer -> appelé depuis <Module>::.cctor
        public class Nested { public class Deeper { } }
    }
}
