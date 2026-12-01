using System;
using System.Collections.Generic;
using System.Numerics;

namespace Kitchensink.Generics
{
    // ---- Types génériques + toutes les contraintes (GenericParamConstraint) ----
    public class Box<T>
    {
        public T Value;
        public static int StaticPerInstantiation;
        public Box(T value) { Value = value; }
        public TResult Map<TResult>(Func<T, TResult> f) => f(Value);   // méthode générique dans type générique
        public class Inner { public T? Ref; }                           // nested dans générique (hérite de T)
        public class InnerGeneric<U> { public T? A; public U? B; }
    }

    public class Pair<TKey, TValue> where TKey : notnull
    {
        public TKey Key = default!;
        public TValue Value = default!;
    }

    public class Constrained<TClass, TStruct, TNew, TBase, TIface, TUnmanaged, TNotNull, TDep, TNullable>
        where TClass : class
        where TStruct : struct
        where TNew : new()
        where TBase : Exception
        where TIface : IComparable<TIface>, IDisposable
        where TUnmanaged : unmanaged
        where TNotNull : notnull
        where TDep : TBase                       // contrainte sur un autre param générique
        where TNullable : class?
    {
        public TNew Make() => new TNew();        // Activator.CreateInstance<T>
    }

    public class SelfReferencing<T> where T : SelfReferencing<T> { }   // CRTP

    public struct GenericStruct<T> where T : struct
    {
        public T A, B;
        public T? Maybe;                         // Nullable<T>
    }

    public interface IRepository<TEntity, in TId> where TEntity : class
    {
        TEntity? Find(TId id);
        IEnumerable<TEntity> All();
    }

    public class Repository<T> : IRepository<T, int> where T : class
    {
        private readonly List<T> _items = new();
        public T? Find(int id) => id >= 0 && id < _items.Count ? _items[id] : null;
        public IEnumerable<T> All() => _items;
    }

    // ---- Méthodes génériques (MethodSpec) ----
    public static class GenericMethods
    {
        public static T Identity<T>(T x) => x;
        public static void Swap<T>(ref T a, ref T b) { (a, b) = (b, a); }
        public static T Max<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) >= 0 ? a : b;
        public static TOut Convert<TIn, TOut>(TIn x, Func<TIn, TOut> f) => f(x);
        public static T Sum<T>(IEnumerable<T> xs) where T : INumber<T>   // generic math (static abstract)
        {
            T acc = T.Zero;
            foreach (var x in xs) acc += x;
            return acc;
        }
        public static unsafe int SizeOf<T>() where T : unmanaged => sizeof(T);
        public static T[] MakeArray<T>(int n) => new T[n];
        public static Dictionary<TKey, List<TValue>> Group<TKey, TValue>(IEnumerable<(TKey, TValue)> xs) where TKey : notnull
        {
            var d = new Dictionary<TKey, List<TValue>>();
            foreach (var (k, v) in xs)
            {
                if (!d.TryGetValue(k, out var l)) d[k] = l = new List<TValue>();
                l.Add(v);
            }
            return d;
        }

        public static void UseThem()
        {
            // Instanciations variées -> TypeSpec / MethodSpec / MemberRef sur TypeSpec
            var b = new Box<int>(5);
            string s = b.Map(i => i.ToString());
            var nested = new Box<string>.InnerGeneric<double>();
            var list = new List<KeyValuePair<string, Box<int[]>>>();
            var nestedGeneric = new Dictionary<int, Dictionary<string, List<Box<Guid>>>>();
            int m = Max(3, 7);
            int sum = Sum(new[] { 1, 2, 3 });
            double sumd = Sum(new List<double> { 1.5, 2.5 });
            int x = 1, y = 2; Swap(ref x, ref y);
            var ext = new ExternalLib.ExternalGeneric<int>.Nested<string>();
            Box<int>.StaticPerInstantiation++;
        }
    }

    // Méthode virtuelle générique (GVM)
    public abstract class Visitor
    {
        public abstract TResult Visit<TResult>(object node);
    }
    public sealed class PrintVisitor : Visitor
    {
        public override TResult Visit<TResult>(object node) => default!;
    }
}
