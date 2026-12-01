using System;
using System.Collections.Generic;
using System.Linq;

namespace Kitchensink.Delegates
{
    // ---- Déclarations de delegates (TypeDef qui hérite de MulticastDelegate) ----
    public delegate void SimpleHandler();
    public delegate int BinaryOp(int a, int b);
    public delegate T Transformer<T>(T input);
    public delegate TOut Converter<in TIn, out TOut>(TIn input);       // variance
    public delegate void RefHandler(ref int x, out string y, in double z);
    public delegate void ParamsHandler(params string[] args);
    public unsafe delegate void PtrHandler(int* p);

    public class TemperatureChangedEventArgs : EventArgs
    {
        public double Old { get; }
        public double New { get; }
        public TemperatureChangedEventArgs(double o, double n) { Old = o; New = n; }
    }

    // ---- Events (table Event + EventMap + MethodSemantics AddOn/RemoveOn/Fire) ----
    public class Thermostat
    {
        // Event "field-like" (add/remove générés avec Interlocked.CompareExchange)
        public event EventHandler<TemperatureChangedEventArgs>? TemperatureChanged;
        public static event Action? GlobalReset;

        // Event avec accesseurs custom
        private readonly List<SimpleHandler> _handlers = new();
        public event SimpleHandler Custom
        {
            add { _handlers.Add(value); }
            remove { _handlers.Remove(value); }
        }

        private double _temp;
        public double Temperature
        {
            get => _temp;
            set
            {
                var old = _temp;
                _temp = value;
                OnTemperatureChanged(new TemperatureChangedEventArgs(old, value));
            }
        }

        protected virtual void OnTemperatureChanged(TemperatureChangedEventArgs e) => TemperatureChanged?.Invoke(this, e);
        public static void Reset() => GlobalReset?.Invoke();
        public void FireCustom() { foreach (var h in _handlers) h(); }
    }

    // ---- Lambdas, closures, method groups, local functions ----
    public class Closures
    {
        private static int StaticTarget(int a, int b) => a - b;
        private int InstanceTarget(int a, int b) => a * b;

        public static int Run()
        {
            int captured = 10;                                   // display class <>c__DisplayClass
            BinaryOp add = (a, b) => a + b;                      // lambda statique cachée (<>c)
            BinaryOp addCaptured = (a, b) => a + b + captured;   // closure
            BinaryOp group = StaticTarget;                       // method group statique
            BinaryOp inst = new Closures().InstanceTarget;       // method group d'instance
            Func<int, Func<int, int>> curry = a => b => a + b;   // closure imbriquée
            Transformer<string> upper = s => s.ToUpperInvariant();
            Converter<object, string> conv = o => o.ToString()!;
            Action<int> act = static x => Console.Write(x);      // static lambda
            Func<int> lazy = () => captured++;
            var natural = (int x) => x * 2;                      // natural type (C# 10)
            var withDefault = (int x = 3) => x;                  // lambda avec param par défaut (C# 12)

            int Local(int x) => x + captured;                    // local function avec capture
            static int StaticLocal(int x) => x * x;              // static local function

            BinaryOp multicast = add;
            multicast += group;
            multicast -= add;

            var expr = (System.Linq.Expressions.Expression<Func<int, int>>)(x => x + 1); // expression tree
            var compiled = expr.Compile();

            return add(1, 2) + addCaptured(1, 2) + group(5, 3) + inst(2, 3) + curry(1)(2)
                 + Local(1) + StaticLocal(3) + lazy() + natural(4) + withDefault() + compiled(1);
        }

        public static IEnumerable<int> Linq(int[] xs) =>
            from x in xs
            where x % 2 == 0
            let y = x * x
            orderby y descending
            select y + 1;
    }

    // ---- Pointeurs de fonctions (C# 9) : sig FNPTR / calli ----
    public static unsafe class FunctionPointers
    {
        public static int Square(int x) => x * x;

        public static int Call()
        {
            delegate*<int, int> fp = &Square;
            delegate* managed<int, int> fp2 = &Square;
            delegate* unmanaged[Cdecl]<int, void> fpCdecl = null;
            delegate* unmanaged[Stdcall, SuppressGCTransition]<int> fpStd = null;
            delegate* unmanaged<int, int*, void> fpUnmanaged = null;
            return fp(4) + fp2(2);   // calli
        }

        public static delegate*<int, int> GetPointer() => &Square;
    }
}
