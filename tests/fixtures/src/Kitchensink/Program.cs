using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Kitchensink.Basics;
using Kitchensink.Delegates;
using Kitchensink.Exceptions;
using Kitchensink.Generics;
using Kitchensink.Inheritance;
using Kitchensink.Modern;
using Kitchensink.StateMachines;
using Kitchensink.Structs;
using Kitchensink.UnsafeCode;

namespace Kitchensink
{
    // Point d'entrée (EntryPointToken dans le CLI header). Exécute un smoke test
    // pour vérifier que le binaire est valide : `dotnet Kitchensink.dll`
    internal static class Program
    {
        private static int Main(string[] args)
        {
            Console.WriteLine("== Kitchensink fixture ==");
            var p = new Person("Ada", 36) + 1;
            Console.WriteLine($"Person: {p}, implicit={(string)p}, species={Person.Species}");
            Console.WriteLine($"Shapes: {new Circle(2).Describe()} / {new Square(3).Describe()}");
            Console.WriteLine($"Closures: {Closures.Run()}  Linq: {string.Join(",", Closures.Linq(new[] { 1, 2, 3, 4 }))}");
            Console.WriteLine($"FnPtr: {FunctionPointers.Call()}");
            Console.WriteLine($"Structs: {StructOps.Use()}  sizeof sum={PointerFun.SizeOfs()}");
            Console.WriteLine($"Unsafe sum: {PointerFun.SumWithPointers(Arrays.Single)}  stackalloc={PointerFun.Stackalloc()}  typedref={PointerFun.TypedRef()}");
            // PointerFun.CallArgList(); // vararg : présent dans le binaire mais non exécutable hors Windows
            Console.WriteLine($"Exceptions: {Handlers.MultiCatch(0)} {Handlers.MultiCatch(1)} {Handlers.MultiCatch(3)} nested={Handlers.Nested()}");
            Console.WriteLine($"Generics: max={GenericMethods.Max(3, 9)} sum={GenericMethods.Sum(new[] { 1.5, 2.5 })}");
            GenericMethods.UseThem();
            Console.WriteLine($"Iterators: {string.Join(",", Iterators.Range(5, 3))}  async={AsyncWork.ConsumeStreamAsync().Result}");
            Console.WriteLine($"Patterns: {ControlFlow.Patterns(new Point(0, 5))} / {ControlFlow.Patterns(new[] { 1, 2, 3 })} / switch={ControlFlow.StringSwitch("theta")}");
            Console.WriteLine($"Records: {new Bird("tweety", true)}  matrix={Arrays.SumMatrix(Arrays.Matrix)}");

            var t = new Thermostat();
            t.TemperatureChanged += (s, e) => Console.WriteLine($"Event: {e.Old} -> {e.New}");
            t.Temperature = 21.5;

            var asm = Assembly.GetExecutingAssembly();
            foreach (var name in asm.GetManifestResourceNames().OrderBy(n => n))
            {
                using var st = asm.GetManifestResourceStream(name)!;
                Console.WriteLine($"Resource: {name} ({st.Length} bytes)");
            }
            Console.WriteLine("OK");
            return 0;
        }
    }
}
